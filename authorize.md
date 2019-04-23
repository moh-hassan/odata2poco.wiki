## Authorization

The authorization process verifies whether you have permission to access the data you want from the server. You may include parameters of authorization to access OData. 
OData2Poco  provides authorization types that make it easy for you to handle authentication protocols.

The supported authorizations are:

- No Auth
- Bearer Token
- Basic auth
- OAuth 2.0 
- Windows NTLM authentication.
- Microsoft Digest authentication.
- Integrated Windows Authentication, enabling users to log in with their Windows credentials.

*Note: OAuth2 is supported by o2pgen v3.1.0+*
   
### Bearer Token
A bearer token is a security token. Any user with a bearer token can use it to access data resources without using a cryptographic key.

To use a bearer token:
Enter in the commandline the value of the token as a password parameter using the short/or long options:

        -p my_token -o token
        --password my_token --outh token
   
### Basic Auth
Basic Auth is an authorization type that requires a verified username and password to access OData resource.
To use Basic Auth:   
Enter the value of the username as and the password parameter:

      -u username -p password -o token
      --user username --password mysecret --outh token


### OAuth 2.0
OAuth 2.0 is an authorization type that enables you to connect to OData service without exposing your password.
OData2Poco  uses the standard OAuth 2 two-legged authentication process, which proceeds as follows:

   Obtaining a token using two-legged authorization is done by Sending a call to the OAuth2 Token server by specifying your client credentials data, and the Token server will return access_token.

The client credentials data are:
Client_id (or application Id)
Client_secret.
The grant_type: client_credentials.



To use the OAuth 2.0 authorization: You have to pass the following parameters:

 - The client_id using the option `-u , --user`
 - The client_secret using the option `-p, --password`
 - The Token endpoind through the  option `--token-endpoint`
- The Token parameters through the  option `--token-params`. 
 
The Token params are key/value pair parameters, each pair is separated by '&' and may include resourse /scope/tenant/... 

          resource=https://url/to/resource&option1=...


These parameters are concatentad as a url querystring with each parameter as a keyvaluepair,e.g client_id=aaaa-bbbb-ccc, separated with Ampersand `'&`and spaces aren't allowed.

For example:

      --token-params "resource=https://myorg.dynamics.com" 
 


OData2Poco connects to the token endpoint and require access_token based on these parameters. The endpoint reply with access_token which is then  paseed to the OData service

If you get an access_token (for example using postman), you can pass it as a password option and you need not to pass client_id,client_secret,Token endpoind and Token params


**Example1:**
 
For OData service of 'Dynamics 365 for Finance and Operations' Use the following batch command:
    
	@echo off
    rem you can use environment variables to set the different options
	set resource=https://abc-123456devaos.cloudax.dynamics.com
	set url="%resource%/v1.0"
	set tenant="e6gaaf8f-c0ef-4c1d-0052-a05006cc86b9"
	set client_id="710bad1c-1d5g-4ecc-8fac-34994f5002b0"
	set client_secret="MNOpqr123LGZ6SP8fCGJrCnvqp2/EmlhFr11mVaQsMvL9"	
	set token-endpoint="https://login.microsoftonline.com/%tenant%/oauth2/token"
	set token-params="resource=%resource%"
    
     O2Pgen -r %url%  -o auth2 -u %client_id% -p %client_secret% ^
        --token-endpoint %token-endpoint%  ^
         --token-params %token-params% -bn -a key json
 
Note: use the symbol `^` to concatenate the options.

**Example2:**

If you get the access_token using postman tool, you can use it as a password option:

     set token=aaa-bbb-cccee
     o2pgen -r https://abc-123456devaos.cloudax.dynamics.com  -o token -p %token%

###Windows NTLM authentication
Enter the Following parameters:

          -o ntlm -u username -p password --domain your_domain

###Microsoft Digest authentication
Enter the Following parameters:

          -o digest -p token 

###Integrated Windows Authentication
If you are logged to the windows domain Active Directory, you can login without passing login parameters. By default outh=none.


**Testing Environment:**

O2pgen in OAuth2 is tested with:

-  Dynamics 365 for Finance and Operations (thanks to @darinvanatta) 
-  https://graph.microsoft.com
-  Dynamic 365 CRM
-  Google Oauth2


 