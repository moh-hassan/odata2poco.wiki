### Command Line Reference:

You can use the short name prefixed by one dash e.g -r or the long name prefixed by double dash e.g --url.

The only required option is -r.

The options are categorized into the following groups:

### Connection Options

Option  | Description
---------------------------------|------------
-r, --url         | Required. URL of OData feed.
-o, --auth       |             (Default: none) Authentication type. Allowed values: _none, basic, token, auth2._
-u, --user | User name in basic authentication /Or client_id in oauth2.
-p,--password      | password or/token Or access_token /Or client_secret in oauth2.
--domain     |           Domain in Active Directory.  
-t, --token-endpoint |   OAuth2 Token Endpoint.
--token-params  | OAuth2 Token Parameters with key=value separated by Ampersand '&' formated as: _client_id=xxx&client_secret=xxx&..._,  no space is allowed.
--proxy   |              Http Proxy in the form: 'server:port'.

For more details about Authorization, see [Authorization](authorize.md)

### Code Generation Options

Option  | Description
---------------------------------|------------
-f, --filename |         (Default: poco.cs) filename to save generated c# code.
-x, --metafile |         Xml filename to save metadata.
-b, --nullable  |  Add nullable data types
-n, --navigation | Add navigation properties
-e, --eager       | Add non virtual navigation Properties for Eager Loading
-i, --inherit      |     for class inheritance from  BaseClass and/or interfaces
-m, --namespace     |    A namespace prefix for the OData namespace
-c, --case    | (Default: none) Type pas or camel to Convert Property Name to PascalCase or CamelCase.
--entity-case  | (Default: none) Type pas or camel to Convert Entity Name to PascalCase or CamelCase
-a, --attribute   |      Attributes, Allowed values: key, req, json, tab, dm, proto, db, display, max, json3, [see Examples](AttributeExamples.md)
-g, --gen-project | Generate a class library (.Net Standard) project csproj/vbproj.
 --include  | Filter the Entities by FullName, case insensitive. Use space delimited list of entity names. Name may include the special characters *  and ?. The char *  represents a string of characters and ? match any single char. [see examples](#--include)
 
### Command Options

Option  | Description
---------------------------------|------------
--show-warning  |        Show warning messages of renaming properties/classes whose name is a reserved keyword.
-v, --verbose    |       Prints C# code to the standard output.
-h, --header  |          print  http header of the service to the standard output.
-l, --list  |            List POCO classes to standard output.
-B, --enable-nullable-reference  |  Enable nullable for all reference types including option -b for primitive  types by adding ? to types
--help  |                Display this help screen.
--version |              Display version information.


## Examples

### --include

- **Filter by Entity Name:** => _--include product_

- **Filter for more than one Entity, use delimited values separated by space**  ==> _--include product customer employee_

- **Filter using '*' placeholder for all characters** ==>  _--include product* cust*_

> Generated classes may be:
> Products , Products_2019 ,Customers , CustomerOrders

- **Filter by Namespace:** => _--include myNamespace.*

> Generated classes is all classes in myNamespace. Other namespaces will be excluded.

- **Filter using ? placeholder for one char :** => _--include product?_

**Remark:**

- Filter is case-insensitive ,e.g, product or PRODUCT or PRoducT is the same.
- Entity is the FullName: Namespace.Name, so every keyword is prefixed by * to include any namespace.

