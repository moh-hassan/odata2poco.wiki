### Command Line Reference:

You can use the short name prefixed by one dash e.g -r or the long name prefixed by double dash e.g --url
The only required option is -r.

The options are categorized into the following groups:

**Connection Options:**

	  -r, --url               Required. URL of OData feed.
	
	  -o, --auth              (Default: none) Authentication type, allowed values: none, basic, token, oauth2.
	
	  -u, --user              User name in basic authentication /Or client_id in oauth2.
	
	  -p, --password          password or/token Or access_token /Or client_secret in oauth2.
	
	  --domain                Domain in Active Directory.  
	
	  -t, --token-endpoint    OAuth2 Token Endpoint.
	
	  --token-params          OAuth2 Token Parameters with key=value separated by Ampersand '&' formated as: 'client_id=xxx&client_secret=xxx&...', no space allowed.
	
	  --proxy                 Http Proxy in the form: 'server:port'.
  
To use these options, review [Authorization](authorize.md)

**Code Generation Options:**

	  -f, --filename          (Default: poco.cs) filename to save generated c# code.
	
	  -x, --metafile          Xml filename to save metadata.
	
	  -b, --nullable          Add nullable data types
	 
	  -n, --navigation        Add navigation properties
	  -e, --eager             Add non virtual navigation Properties for Eager Loading
	 
	  -i, --inherit           for class inheritance from  BaseClass and/or interfaces
	
	  -m, --namespace         A namespace prefix for the OData namespace
	
	  -c, --case              (Default: none) Type pas or camel to Convert Property Name to PascalCase or CamelCase
	
	  -a, --attribute         Attributes, Allowed values: key, req, json,tab,dm,proto,db,display
	
	  --lang                  (Default: cs) Type cs for CSharp, vb for VB.NET
	  -g, --gen-project       Generate a class library (.Net Stnadard) project csproj/vbproj.
 
**Command Options:**

	  --show-warning          Show warning messages of renaming properties/classes whose name is a reserved keyword.
	
	  -v, --verbose           Prints C# code to the standard output.
	
	 -h, --header            print  http header of the service to the standard output.
	
	  -l, --list              List POCO classes to standard output.
	
	  --help                  Display this help screen.
	
	  --version               Display version information.

