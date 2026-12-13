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

### Constraints

- Invalid requests should be rejected before calling the bank
- There should be resilience around bank integration
- Payments should be idempotent
- Each payment attempt should have a stable identifier so it is individually observable
- The solution should prioritize consistency. A payment should be treated as a single transaction and only be retrievable once its outcome has been fully determined
- The solution should record enough detail at each stage of processing to make production investigation possible
- Sensitive card data should not be stored or logged

### Assumptions

- Payment outcomes and internal audit records are persisted together as a single transaction, while any external audit or reporting integration happens asynchronously and must not affect the API response
- Logs are written locally and then exported to the external log management system
- The solution is deployed as a containerized application
- A card is treated as valid until the end of its expiry month
- Card expiry date is provided in UTC
- Currency provided in exact ISO format capitalised
- Amount should be none-negative and greater than zero
- CVV should also not be stored or printed
- In the real serivce we would also add healthcheck on the BAnk http integration to alert us when the service is down
- Standart dotnet Pollyresilience would be enough for Bank service and wont cause issues (3 retries; Ciruit Breaker if Faliure Ration at 10%).

### Decisions

- The solution favors consistency over availability because incorrect or duplicated payments are catastrophic
- The payment lifecycle is modeled with explicit states so that valid transitions are clear and enforceable. This reduces the risk of contradictory or invalid payment outcomes being recorded
- A simple single-service design was chosen to keep the solution focused, understandable, and proportionate to the scope of the challenge
- Idempotency is enforced before the bank call to prevent double billing. By reserving or identifying the payment attempt first, only one request is allowed to perform the bank call while others wait and then reuse the resulting outcome
- The solution intentionally avoids unnecessary infrastructure or distributed patterns beyond what is needed for the challenge scope

### Design

#### Process Payment Endpoint Design

```mermaid
graph LR;
    A[POST /payments] --> B[Validate Request];
    B -->|Invalid| C[Return Rejected];
    B -->|Valid| D[Check Idempotency];

    D -->|Duplicate| E[Load Existing Payment Attempt];
    D -->|New Request| F[Create Pending Payment Attempt];

    E -->|Pending| G[Wait and Re-read];
    G --> E;
    E -->|Final State| H[Return Existing Result];

    F --> I[Call Acquiring Bank];
    I -->|Authorized| J[Set Status Authorized];
    I -->|Declined| K[Set Status Declined];
    I -->|Error or Timeout| L[Set Status Bank Error];

    J --> M[(Persist Payment Attempt and Audit Entry)];
    K --> M;
    L --> M;

    M --> N[Return Payment Response or 5xx Error];
```

#### Retrieve Payment Endpoint Design

```mermaid
graph LR;
    A[GET /payments by id] --> B[Validate Id];
    B -->|Invalid| C[Return Bad Request];
    B -->|Valid| D[(Load Payment From Database)];

    D -->|Not Found| E[Return Not Found];
    D -->|Pending or Bank Error| E;
    D -->|Authorized or Declined| F[Map Stored Payment To Response];

    F --> G[Return Payment Details];
```
