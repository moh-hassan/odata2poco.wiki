//https://dotnetfiddle.net/r8ODK1
//@nuget: OData2Poco -Version 6.2.0

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OData2Poco;
using OData2Poco.Api;
using OData2Poco.Http;
using System.IO;
					
public class Program
{
	public static async Task Main()
	{
		Console.WriteLine("Hello Odata2Poco");
		await Demo();
	}

	 
	 
 static async Task Demo()
	 {		
	 //Poco generation is 3 steps:
	 //1)define Odata http connection
			 string url = "http://services.odata.org/V4/OData/OData.svc";			
			
			 var cs = new OdataConnectionString
			 {
				 ServiceUrl = url          
			 };
	 
	   //2) define pocosetting, or use default
			 var ps = new PocoSetting();
			
			 try
			 {
		//3) generate code		 
				 var code = await O2P.GeneratePocoAsync(cs, ps);
				 Console.WriteLine(code);
			 }
			 catch (Exception e)
			 {
				 Console.WriteLine(e.Message);
			 }
			 // var x = new Odata2Poco.V600.Odata2Poco();
		 }
 }
