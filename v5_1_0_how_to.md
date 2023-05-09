# OData2Poco Version 5.1.0

OData2Poco v5.1.0 include many valuable new fatures and enhancement.
You can download the packages from nuget site.
OData2Poco is cross-platform support Windows, macOS, and Linux.


## What’s New in v5.1:

- Reading argument value from file
- Use option Configuration File in the CommandLine.
- Reading password from keyboard.
- Setting of TLS in Http Connection.
- Add comments to the header of c# to mark the openType classes.
- Password is no more stored as plain text. A new SecurePassword class is used.
- Support repeating arguments in commandLine for sequence args.
- Allow setting of SSL/TLS protocols with option "--ssl".
- Allow to SkipCertificationCheck in Odata http connection in the commandLine.
- Allow to specify Http header in Odata http connection in the commandLine. 

## Reading argument value from file

If you use tte `--auth token` to connect with oData service, you can pass the file containing the token using a prefix `@@` like `@@path/to/token.txt`.

### Example

```
-r http://myservice.com -auth token -p @@tripToken.txt
```
The above exampl use the file tripToken.txt which contain the token. 
 

## Use  option Configuration File in the CommandLine

A. How the configuration File Work

You can automate the execution of o2pgen by specifying a configuration file when you start O2pgen.  The configuration file is a text file with  extension ".txt" or any extension you want.
O2pgen uses the values contained in the configuration file to provide the options of the arguments of the commandLine.  

B- Running o2pgen Using a configuration File

Now, you are ready to run  at the command line, specifying the configuration file you created. For help information about the full set of these options, run the command with the help option, for example:
```
> o2pgen --help
```

To run o2pgen using a configuration file named myconfig.txt, prefix the file name with @:
```
REM Don't include extra parametrs when you call the configuration file.

O2pgen @path/to/myconfig.txt
```
the File may be relative or absolute one.

If you specify a relative path to the configuration file, it will be relative to the current working directory.

The  following rules are applied to the configuration file:
- Every line may contain one or more option.
The Comment lines  are started with # and it will be ignored.
The  empty lines will be ignored.
- Option values can be Environment variables based on the standard of the operating system. On windows, it is contained between % %, e.g `%TOKEN%` and case insensetive.
In Linux/Mack Os it prefixed by $, e.g `$TOKEN`. It read based on OS.
- If the option value is ? for password, o2pgen read value from keyboard. e.g `-p ?`
- If the option value is preceded by `@@`. The value will be read from file on disk. For example a token is stored in file named `path/to/token.txt`. This help in reading tokens stored in files. Also you can include external file by `@@fileName` which may be shared betwwen different configuration files.
- The sequence options (multi values), can be written in multi lines, like:

 ```
 # attributes -a can be one line:  key,req,json or be written in multilines
 -a key
  req
  json
```

- Configuration file can include other configuration file using the command `#include myconfig2.txt`

You can create different configuration  files per service and use the  required one as needed.

### c- The default configuration file
If you run o2pgen without any parameter and the current directory include file named `o2pgen.txt`, it will be used as a configuration file.

#### Example1:
The next configuration file config1.txt, contains environment variables in windows with comments and empty lines.
```
#-------Odata Service 
#for development test
#-r https://localhost/odata

# for production
-r https://services.odata.org/V4/OData/OData.svc
--auth oauth2 
 # environment var: client_id
-u %client_id%     
-p %client_secret% 
--token-endpoint https://MtTokenServer.us.com/oauth/token
--token-params  "audience=https://www.todo.com"
-v
```
To use:
```
o2pgen @config1.txt
```

#### Example 2:

The file config2.txt, read password from keyboard.
```
-r https://services.odata.org/V4/OData/OData.svc
--auth basic 
-u user1
# read password from keyboard
-p ?
```
To use:
```
o2pgen @config2.txt
```

#### Example 3: 
The file config3.txt, read token from file.
```
-r https://services.odata.org/V4/OData/OData.svc
--auth token 
# read password from keyboard
-p @@path/to/mytoken.txt
```
#### Example 4: 
The file config3.txt, read token from file.
```
-r https://services.odata.org/V4/OData/OData.svc
--auth none
# new feature, to pass header to httpClient
# authentication read token from environment var
--http-header "Authorization=Bearer %token%"
    key1=123
    key2=abc
    Accept=application/json

```
#### Exampl 5:
This example show how to include file that has common options in the configuration file.

The file `header.txt` has a shared options used with other configuration files 

a) Create a text file named `header.txt` with the contents:

```
# file: header.txt
#shared options. Define Header -H
# token is an environment variable. in Linux use $token instead.
 -H "Authorization=Bearer %token%"
   key1=123
   key2=abc
   Accept=application/json
```
b) Create the main configuration file named `config5.txt` that refer to the previous file `header.txt`

```
#File: config5.txt
#--url http://localhost/odata
-r https://services.odata.org/TripPinRESTierService

# attribute list in multi lines
-a key
  req
  json

#include the shared file header.txt (relative or absolute path)
#include header.txt
```

To use
```
o2pgen @config5.txt
```
Now config5.txt contain all the parameters of both files.
-----
## New option: `--http-header` or `-H`
You can pass header to httpClient. Http Header as a list of key/value pair separated by ';' e.g. key1=value1;ky2=value2.

#### Example
Pass Bearer token for Authorization plus extra headers. Note that auth is none.

```
--url http://localhost/odata --auth none ^
--http-header "Authorization=Bearer %token%";key1=123;key2=abc
```
-----------
## Reading password from keyboard
The password can be entered from the keyboard by using the value ? 
#### example
```
-u user1 -p ?
```
Then a message `Enter password:` is displayed on the screen waiting to enter password using the keyboard. The password is displayed as `*****`.

O2pgen store the password temporary in a security class(a new feature) then dispose it ASAP.

--------
## Setting of TLS in Http Connection.

-----

## Add comments to the header of c# to mark the openType classes.

----

## Password is no more stored as plain text. A new SecurePassword class is used.

----

## Support repeating arguments in commandLine for sequence args.

------

## Allow setting of SSL/TLS protocols with option "--ssl".

-----

## Allow to SkipCertificationCheck in Odata http connection in the commandLine.

---

## Allow to specify Http header in Odata http connection in the commandLine. 

----
