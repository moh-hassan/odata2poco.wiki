
- List the names of Entities

 public void Filter_by_namespace_and_one_char_Test()
var filter = new List<string> { "NameSpace1.entity?" };

 var filter = new List<string> { "NameSpace1.*" };

  public void Filter_by_multi_values_Test()
   var filter = new List<string> { "entity?" };


     public void Filter_by_star_test()
     var filter = new List<string> { "entity*" };

 public void Filter_by_name_Test()
   var filter = new List<string> { "entity1" };

   filter consider dependency for baseType and properties with cascaded dependency
   see trippen
   