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
   
### Bearer authentication
A bearer token is a security token. Any user have a bearer token can use it to access data resources without using a cryptographic key.

To use a bearer token:
Use Authentication type `token` with the option  `(-o token)`.
Enter in the commandline the value of the token as a password parameter using the short/or long options:

        -p eyJhbGciOiJSUzI.. -o token
        #Or
        --password eyJhbGciOiJSUzI --outh token

The library pass the token to the headerRequest of HttpClient
   
### Basic Auth
Basic Auth is an authorization type that requires a verified username and password to access OData resource.
To use Basic Auth:   
Enter the value of the username as and the password parameter:

      -u username -p password -o basic
      --user username --password mysecret --outh token


### OAuth 2.0
OAuth 2.0 is an authorization type that enables you to connect to OData service without exposing your password.
OData2Poco  uses the standard OAuth 2 two-legged authentication process, which proceeds as follows:

   Obtaining a token using two-legged authorization is done by Sending a call to the OAuth2 Token server by specifying your client credentials data, and the Token server will return access_token.

The client credentials data are:
```
Client_id 
Client_secret
grant_type: client_credentials
```


To use the OAuth 2.0 authorization: You have to pass the following parameters:

 - The client_id using the option `-u , --user`
 - The client_secret using the option `-p, --password`
 - The Token endpoind through the  option `--token-endpoint`
- The Token parameters through the  option `--token-params`. 
 
The Token params are key/value pair parameters(without client_id, client_secret because they pass as described above).
Each pair is in the form `key:value` and they are separated by '&' and may include resourse /scope/tenant/... 

          resource=https://url/to/resource&option1=...


For example:

      --token-params "resource=https://myorg.dynamics.com&audience=http:/my_app" 
 


OData2Poco connects to the token endpoint (Oauth2 server) and require access_token based on these parameters. The endpoint reply with access_token which is then  paseed to the OData service.

If you get an access_token (for example using postman), you can pass it as a password option and you need not to pass client_id,client_secret,Token endpoind and Token params


### Example1: using Oauth2 authentication:
 
For OData service of 'Dynamics 365 for Finance and Operations' Use the following PowerShell script:

**In PowerShell** 

```powershell
# Oauth2 example	
# Set the value of options
$resource='https://abc-123456devaos.cloudax.dynamics.com'
$url="$resource/v1.0"
$tenant="e6gaaf8f-c0ef-4c1d-0052-a05006cc86b9"
$client_id="710bad1c-1d5g-4ecc-8fac-34994f5002b0"
$client_secret="MNOpq23LGZ6SP8fCGJrCnvqp2/EmlhFr11mVaQsMvL9"	
$token_endpoint="https://login.microsoftonline.com/$tenant/oauth2/token"
set token-params="resource=$resource"
# run the command
O2Pgen.exe -r $url  -o auth2 -u $client_id `
-p $client_secret  `
--token-endpoint $token_endpoint  `
--token-params $token-params  #other options
 ```
**Note:** use the symbol backtick ` to concatenate the arguments.

### Example2: using Bearer authentication

If you have  the `access_token` or get it in postman tool, you can use it as a password option:

**In PowerShell** 

```powershell
$token='aaa-bbb-cccee'
$url='https://abc-123456devaos.cloudax.dynamics.com'
o2pgen.exe -r $url  -o token -p $token
```
### Example3: using Basic authentication

If you Access server using basic authentication with   user and password :

**In PowerShell** 

```powershell
$user='aaa-bbb-cccee'
$password='secret'
$url='https://abc-123456devaos.cloudax.dynamics.com'
o2pgen -r $url  -o basic -u user1 -p $password
```
### Example4: Windows NTLM authentication

```powershell
$url='https://abc-123456devaos.cloudax.dynamics.com'
o2pgen.exe -r $url  -o ntlm -u username -p password `
 --domain your_domain
```

### Example5: Microsoft Digest authentication
Enter the Following parameters:

          -o digest -p token 

### Example6: Integrated Windows Authentication
If you are logged to the windows domain Active Directory, you can login without passing login parameters. By default 
```
o2pgen.exe -r $url -o none
#or without option -o
o2pgen.exe -r $url 
```

**Testing Environment:**

O2pgen in OAuth2 is tested with the following service:

-  Dynamics 365 for Finance and Operations (thanks to @darinvanatta) 
-  https://graph.microsoft.com
-  Dynamic 365 CRM
-  Google Oauth2


 