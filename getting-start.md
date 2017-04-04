## Getting started ##

Getting POCO class Model with control of code generation from OData feeds has never been easier than using OData2Poco Commandline tool (CLI). 

OData2Poco CLI allows you to create POCO classes in just a few seconds.

The instructions contained here will help you to use OData2Poco commandline (o2pgen.exe) in short time and with little effort.


**Download**

OData2Poco commandline (o2pgen.exe) (Last Version [![NuGet](https://img.shields.io/nuget/v/OData2Poco.svg)](https://www.nuget.org/packages/OData2Poco.CommandLine/)) can be downloaded from nuget site.

In  Visual Studio,write this command at Package Manager Console:

      PM> Install-Package OData2Poco.CommandLine

The program o2pgen.exe (one file) is installed in a folder named o2p.

**Generating the model with minimal (no configuration):**

To generate POCO classes for the service "http://services.odata.org/V4/Northwind/Northwind.svc", type the following command:

     o2p\o2pgen -r http://services.odata.org/V4/Northwind/Northwind.svc/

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

The next sections describe how to control code generation based on your needs and model usage.
