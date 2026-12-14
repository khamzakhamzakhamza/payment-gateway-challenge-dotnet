# Illia Khamza - Payment Gateway Challenge

<details>

<summary> 
Requirements
</summary>
The product requirements for this initial phase are the following:

- A merchant should be able to process a payment through the payment gateway and receive one of the following types of response:
    - Authorized - the payment was authorized by the call to the acquiring bank
    - Declined - the payment was declined by the call to the acquiring bank
    - Rejected - No payment could be created as invalid information was supplied to the payment gateway and therefore it has rejected the request without calling the acquiring bank
-  A merchant should be able to retrieve the details of a previously made payment

#### Processing a payment
The payment gateway will need to provide merchants with a way to process a card payment. To do this, the merchant should be able to submit a request to the payment gateway. A payment request must include the following fields:

| Field        | Validation rules                     | Notes                                                                                                                                                                               |
|--------------|--------------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Card number  | Required                             |                                                                                                                                                                                     |
|              | Between 14-19 characters long        |                                                                                                                                                                                     |
|              | Must only contain numeric characters |                                                                                                                                                                                     |
| Expiry month | Required                             |                                                                                                                                                                                     |
|              | Value must be between 1-12           |                                                                                                                                                                                     |
| Expiry year  | Required                             |                                                                                                                                                                                     |
|              | Value must be in the future          | Ensure the combination of expiry month + year is in the future                                                                                                                      |
| Currency     | Required                             | Refer to the list of [ISO currency codes](https://www.xe.com/iso4217.php). Ensure your submission validates against no more than 3 currency codes                                   |
|              | Must be 3 characters                 |                                                                                                                                                                                     |
| Amount       | Required                             | Represents the amount in the minor currency unit. For example, if the currency was USD then <ul><li>$0.01 would be supplied as 1</li><li>$10.50 would be supplied as 1050</li></ul> |
|              | Must be an integer                   |                                                                                                                                                                                     |
| CVV          | Required                             |                                                                                                                                                                                     |
|              | Must be 3-4 characters long          |                                                                                                                                                                                     |
|              | Must only contain numeric characters |                                                                                                                                                                                     |

Responses for payments that were sucessfully sent to the acquiring bank must include the following fields:

| Field                 | Notes                                                                                                                                                                               |
|-----------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Id                    | This is the payment id which will be used to retrieve the payment details. Feel free to choose whatever format you think makes most sense e.g. a GUID is fine                       |
| Status                | Must be one of the following values `Authorized`, `Declined`                                                                                                                        |
| Last four card digits | Payment gateways cannot return a full card number as this is a serious compliance risk. However, it is fine to return the last four digits of a card                                |
| Expiry month          |                                                                                                                                                                                     |
| Expiry year           |                                                                                                                                                                                     |
| Currency              | Refer to the list of [ISO currency codes](https://www.xe.com/iso4217.php). Ensure your submission validates against no more than 3 currency codes                                   |
|                       |                                                                                                                                                                                     |
| Amount                | Represents the amount in the minor currency unit. For example, if the currency was USD then <ul><li>$0.01 would be supplied as 1</li><li>$10.50 would be supplied as 1050</li></ul> |

#### Retrieving a payment’s details
The second requirement for the payment gateway is to allow a merchant to retrieve details of a previously made payment using its identifier. Doing this will help the merchant with their reconciliation and reporting needs. The response should include a masked card number and card details along with a status code which indicates the result of the payment.

| Field                 | Notes                                                                                                                                                                               |
|-----------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Id                    | This is the payment id which will be used to retrieve the payment details. Feel free to choose whatever format you think makes most sense e.g. a GUID is fine                       |
| Status                | Must be one of the following values `Authorized`, `Declined`                                                                                                                        |
| Last four card digits | Payment gateways cannot return a full card number as this is a serious compliance risk. However, it is fine to return the last four digits of a card                                |
| Expiry month          |                                                                                                                                                                                     |
| Expiry year           |                                                                                                                                                                                     |
| Currency              | Refer to the list of [ISO currency codes](https://www.xe.com/iso4217.php). Ensure your submission validates against no more than 3 currency codes                                   |
|                       |                                                                                                                                                                                     |
| Amount                | Represents the amount in the minor currency unit. For example, if the currency was USD then <ul><li>$0.01 would be supplied as 1</li><li>$10.50 would be supplied as 1050</li></ul> |

</details>

## Solution

This solution implements a simple payment gateway API that allows a merchant to:
- process a card payment
- retrieve a previously processed payment by id
The application is structured into separate layers:
- `PaymentGateway.Api` for HTTP endpoints and request/response models
- `PaymentGateway.Core` for application orchestration
- `PaymentGateway.Infrastructure` for bank and persistence concerns

### Assumptions

- A card is treated as valid until the end of its expiry month
- Currency is expected in uppercase ISO format
- The following resilience settings are sufficient for the bank integration:
  - Each bank call has a 10 second timeout, after which the request is treated as failed rather than being allowed to hang indefinitely
  - A circuit breaker is applied to the bank integration so that if the bank starts failing often enough, the application temporarily stops sending requests to it instead of continuing to make failing calls
  - The circuit breaker opens when failures exceed 10% of requests over a 30 second window, provided at least 10 requests were made, and once opened it remains open for 5 seconds before allowing traffic again

### Decisions

- A simple single-service design was chosen to keep the solution focused, understandable, and proportionate to the scope of the challenge
- The solution intentionally avoids unnecessary infrastructure or distributed patterns beyond what is needed for the challenge scope
- Observability is provided through logging: each payment creation and retrieval is assigned a unique correlation id, which is included in every log entry for that call (start, bank call completed, persisted, failed), so a single call can be traced through the logs. Only completed payments (`Authorized` or `Declined`) are persisted; the correlation id, the `Pending` status and failed or unknown bank outcomes are not stored
- Idempotency was considered as part of the design, but it was not implemented because doing so would require introducing an explicit idempotency key or equivalent unique request identifier to the contract, which would extend the task beyond its stated requirements

### Design

#### Process Payment Endpoint Design

```mermaid
graph LR;
    A[POST /payments] --> B[Validate Request];
    B -->|Invalid| C[Return 400 Bad Request];
    B -->|Valid| D[Map Request To Payment Aggregate];
    D --> E[Call Payment Service];
    E --> F[Call Acquiring Bank];
    F -->|Authorized| G[Set Status Authorized];
    F -->|Declined| H[Set Status Declined];
    F -->|Error or Timeout| I[Return 5xx Error];
    G --> J[(Persist Payment)];
    H --> J;
    J --> K[Return Payment Response];
```

#### Retrieve Payment Endpoint Design

```mermaid
graph LR;
    A[GET /payments by id] --> B[Validate Id];
    B -->|Invalid| C[Return Bad Request];
    B -->|Valid| D[Call Payment Service];
    D --> E[(Load Payment From Database)];
    E -->|Not Found| F[Return Not Found];
    E -->|Found| G[Map Payment To Response];
    G --> H[Return Payment Details];
```
## Running the Solution

The API is containerized and can run fully in Docker

```powershell
docker-compose up
```

This starts the bank simulator on `http://localhost:8080` and the API on `http://localhost:8081`.

Swagger UI is available at `http://localhost:8081/swagger`.

The bank simulator decides the result by the last digit of the card number:
- odd (1, 3, 5, 7, 9) - `Authorized`
- even (2, 4, 6, 8) - `Declined`
- 0 - the simulator returns a 503, which the API returns as a 503

## Running the Tests

```powershell
dotnet test
```

## API

### Process payment
```http
POST /api/payments
```
Example request:
```json
{
  "cardNumber": "2222405343248877",
  "expiryMonth": 12,
  "expiryYear": 2027,
  "currency": "GBP",
  "amount": 100,
  "cvv": "123"
}
```
Example successful response:
```json
{
  "id": "69561d2f-db86-487b-9e07-d13a99c7dfff",
  "status": "Authorized",
  "cardNumberLastFour": "8877",
  "expiryMonth": 12,
  "expiryYear": 2027,
  "currency": "GBP",
  "amount": 100
}
```
### Retrieve payment
```http
GET /api/payments/{id}
```
Example response:
```json
{
  "id": "69561d2f-db86-487b-9e07-d13a99c7dfff",
  "status": "Authorized",
  "cardNumberLastFour": "8877",
  "expiryMonth": 12,
  "expiryYear": 2027,
  "currency": "GBP",
  "amount": 100
}
```
### Status codes

| Status | Endpoint | Meaning |
|--------|----------|---------|
| 201 Created | `POST /api/payments` | The payment was sent to the bank and is `Authorized` or `Declined`. The `Location` header points to `GET /api/payments/{id}` |
| 200 OK | `GET /api/payments/{id}` | The payment was found |
| 400 Bad Request | `POST /api/payments` | The request failed validation and was `Rejected` without calling the bank. The body contains `status` and a per-field `errors` dictionary |
| 404 Not Found | `GET /api/payments/{id}` | No payment exists with that id |
| 503 Service Unavailable | `POST /api/payments` | The bank could not be reached, timed out, returned a 5xx, or the circuit breaker is open. The payment is not persisted |
| 500 Internal Server Error | Any | An unexpected error, including the bank rejecting the request with a 4xx |
