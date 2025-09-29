## Intro
 - This submission achieves the following requirements:
	- Payments can be made to the gateway.
	- They are returned as either declined or authorized if sent to the bank.
	- They are returned as rejected if they fail validation.
	- Payments can be retrieved from the gateway at a later date.
	- All properties are validated against the validation rules.
	- There are a range of automated tests covering the implementation, both unit and component.
	
## Assumptions
	- The bank will always return a the given status codes (200, 400, 503).
	- The Month/Year format will always be MM/yyyy, with January - September being represented by single digit 1 - 9.
	- We do not want to store payments that failed validation, or when an error is returned from the bank.
	- Response code for both authorized and declined should be uniform (200).
	- Amount can be both positive and negative.
	
## Running the solution
	- Have the required dependencies installed.
		- .NET 8 SDK
		- Docker (for running the bank service).
		
	- Build the solution.
		- From Visual Studio if installed.
		- From the command line using `dotnet build` in root directory.
		
	- Run the bank service.
		- `docker compose up` from the root directory.
		
	- Run the project.
		- From Visual Studio if installed.
		- From the command line using `dotnet run` in the `payment-gateway-challenge-dotnet\src\PaymentGateway.Api` directory.
		
	- Run the tests.
		- From Test Explorer in Visual Studio.
		- From the command line using `dotnet test` in the `payment-gateway-challenge-dotnet\test\PaymentGateway.Api.Tests` directory.
	
		
	
		