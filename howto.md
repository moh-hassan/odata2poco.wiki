## How to ##

**Generating [Key] Attribute for the properties**

e.g.

	[Key]
	public int CategoryID {get;set;} 

Use the options: -k

  or -a key

**Note**: Only [Key] is generated if the property is defined in the Xml Metadata as key.

----------


**Generating [Required] Attribute for the properties**

e.g. 

	[Required]
	public int CategoryID {get;set;} 

Use the option:  ` -q  `

Or the option:    ` -a required `

Or the first three letters,e.g:  `-a req`

**Note**: Only [Required] is generated if the property is defined in the Xml Metadata as required.

----------


**Generating Nullable Data Type for the properties**

e.g.

    public short? ReorderLevel {get;set;}

Use option   `  -b  `


**Note**: Only the symbol **"?"** is generated if the property is defined in the Xml Metadata as Nullable.

----------


**Generating JsonProperty for the properties with camelCase**

e.g.

     [JsonProperty(PropertyName = "CategoryID")]
	 public int categoryID {get;set;} //PrimaryKey not null

use for for jsonProperty:  ` -j `
use for for camelCase:   ` -c camel`

**Note**: to use PasCase, use the option: `-c pas`

 

----------


  