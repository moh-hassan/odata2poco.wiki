### Command Line Reference:

You can use the short name prefixed by one dash e.g -r or the long name prefixed by double dash e.g --url
The only required option is -r.

The following table describe the different options:


option | Description
-------|---------
_-r, --url_|**Required**. URL of OData feed.
_-u, --user_|User name for authentication.
_-p, --password_|password for authentication.
_-f, --filename_| filename to save generated c# code (Default: poco.cs).
_-x, --metafile_|      Xml filename to save metadata.
_-v, --verbose_|        Prints C# code to standard output.
_-d, --header_|         List  http header of the service
_-l, --list_|           List POCO classes to standard output.
**Controling Model Generation:**
  -k, --key|           Add Key attribute [Key] to the property.
  -t, --table|          Add [Table] attribute to the property.
  -q, --required|       Add [Required] attribute to the property.
  -n, --navigation|     Add navigation properties
  -e, --eager|          Add the virtual modifier to the property (for lazy Loading)
  -b, --nullable|       Add nullable symbol to the data types e.g int? (if it's nullable in the model)
  -i, --inherit|       for class inheritance from  Base Class and/or interfaces
  -m, --namespace|     A namespace prefix for the OData namespace(the default using the namspace of the OData model)
  -c, --case|           Type pas or camel to Convert Property Name to PascalCase or CamelCase (Default: none)
  -a, --attribute|     Type all attributes separated by one or more space. Allowed words are: key required json table. that is equivalant to the options: -k -q -j -t
  -j, --Json|          (Default: False) Add [JsonProperty] Attribute, example:
