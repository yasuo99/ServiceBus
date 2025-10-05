namespace ServiceBus.Dev.Const
{
    public class ClassTemplate
    {
        public const string Default_class_template = "using System; " +
            "using ServiceBus.SDK;" + 
            "namespace {{NameSpace}} {public class [ClassName]{ " +
            "[ClassBody]" +
            "}}";
    }
}
