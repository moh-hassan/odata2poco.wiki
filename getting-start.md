## Getting started

Getting POCO class Model with control of code generation from OData feeds has never been easier than using OData2Poco Commandline tool (a.k.a o2pgen.exe). 

OData2Poco CLI allows you to create POCO classes in just a few seconds.

The instructions contained here will help you to use OData2Poco commandline (o2pgen.exe) in short time and with little effort.


**Install from nuget gallery**

OData2Poco commandline (o2pgen.exe) can be installed from either nuget gallery or Chocolatey gallery.

In  Visual Studio,run this command at Package Manager Console:

      Install-Package OData2Poco.CommandLine

The program o2pgen.exe (one file) is installed in a folder named o2p.

**Install from Chocolatey Gallery**

Run the following command from cmd window shell:

         choco install odata2poco-commandline

choco add o2pgen.exe to the path of the machine, and you can run it without path


**Generating the model with minimal (no configuration):**

To generate POCO classes for the service "http://services.odata.org/V4/Northwind/Northwind.svc", type the following command:

     o2pgen -r http://services.odata.org/V4/Northwind/Northwind.svc/

Now, you find the following text in the console:

     Start processing url: http://services.odata.org/V4/Northwind/Northwind.svc/
     Saving generated code to file : poco.cs
     Total processing time: 1.261 sec (time may be different)


The command generate  a complete CSharp model for the OData service and save the code in a file named poco.cs (default file name, but you can control name and location )

You can review the generated code [[Default model|NorthwindModel-V4.md]]

You can include the model in your project and build your API-client application using the POCO typed classes.


The generated model haven't navigation properties of the class.
For example: Category class have no property for the Product class


**Generating POCO model including navigation properties**

Type the following command by adding the option -n

       o2pgen -r http://services.odata.org/V4/Northwind/Northwind.svc/ -n

or you can merge the options as below:

     o2pgen -nr http://services.odata.org/V4/Northwind/Northwind.svc/ 

It's simple. Is it?

Show screen capture:

<img src="Animation2.gif" alt="o2pgen" width="700" height="400"/>
<!--![alt text](Animation2.gif "Title") -->

The next sections describe how to control code generation based on your needs and model usage.


## See Also

- To filter the model and narrow the generated classes, see [[--include|CommandLine-Reference#--include]]
- [[All commandline Options|CommandLine-Reference]]

## Using the net-core Global tool dotnet-o2pgen
dotnet Global tool (OData2Poco.dotnet.o2pgen V3.0.3) is published on 1 Feb, 2019
You can install by runing the command:

        dotnet tool install --global OData2Poco.dotnet.o2pgen --version 3.0.3 

You can run :

        dotnet o2pgen -r http://services.odata.org/V4/Northwind/Northwind.svc  -v

You have the same options of the console tool: o2pgen

### Run the global tool using Msbuild Task
 You can auto run `dotnet o2pgen` from within MsBuild Task and save code in the project folder.

 Add the next Msbuild target to your project and modify command parameters as needed.
 When the property `EnableCodeGeneration` is set to `false`, no code is generated.
 The generated code is saved to file `northwind.cs` in the folder Model in the root of the project.

 ```xml
<Target Name="GenerateCode" BeforeTargets="Build">
		<PropertyGroup>
			<EnableCodeGeneration>true</EnableCodeGeneration>
		</PropertyGroup>
		<Exec  Condition="$(EnableCodeGeneration)"
		  Command="dotnet o2pgen -r http://services.odata.org/V4/Northwind/Northwind.svc/ -f  $(MSBuildProjectDirectory)\Model\northwind.cs -B">
		</Exec>
	</Target>
 ```    