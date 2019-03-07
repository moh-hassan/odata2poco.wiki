To start developing using the Class Library OData2Poco using C# and VS2017, download the [demo project](https://github.com/moh-hassan/odata2poco/releases/download/3.1.0.360/OData2Poco.Demo.zip "demo project")
install the class library using the command:

        Install-Package OData2Poco -Version 3.1.0 

Note: The class library is hosted in the [nuget Gallery]( https://www.nuget.org/packages/OData2Poco/)

- Define the OdataConnectionString

           var connString = new OdataConnectionString
            {
                ServiceUrl = "http://services.odata.org/V4/OData/OData.svc",
                Authenticate = AuthenticationType.none,
            }

- Define the PocoSetting

           var setting = new PocoSetting
            {
                Attributes = new List<string> { "key"},
                AddNavigation = true,
                AddNullableDataType = true,
            };

- Generate c# code:

               var o2p = new O2P(setting);
                var code = await o2p.GenerateAsync(connString);

The complete source code is:

	internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Hello OData2Poco Demo!");
          // string client_id="<Enter client id /or application id here>";
          // string client_secret="<Enter client secret  here>";

            //define connection parameters
            var connString = new OdataConnectionString
            {
                ServiceUrl = "http://services.odata.org/V4/OData/OData.svc",
                Authenticate = AuthenticationType.none,

                //for oauth2
                //Authenticate = AuthenticationType.oauth2,
                //UserName = client_id,  
                //Password = client_secret,  
                //TokenParams = "resource=...",
                //TokenUrl = "https://url/of/tokenserver",
                
            };
            var setting = new PocoSetting
            {
                Attributes = new List<string> { "key"},
                AddNavigation = true,
                AddNullableDataType = true,
            };

            try
            {
                var o2p = new O2P(setting);
                var code = await o2p.GenerateAsync(connString);
                Console.WriteLine(code);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Press any key to exit");
                Console.ReadKey();
            }            
          
        }
    }

### Generating code using T4 Template
A T4 template is included in the demo project
Configure the connection parameters and PocoSetting as above