using System;
using System.Collections.Generic;
using System.Text;
using Lab2_Flyweight;

namespace task_6
{
    public class HtmlBookParser
    {
        private FlyweightFactory _factory = new FlyweightFactory();

        public LightElementNode Parse(string text)
        {
            var body = new LightElementNode(_factory.GetElementInfo("div", "block", "double"));
            string[] lines = text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;

                LightElementInfo info;

                if (i == 0) 
                    info = _factory.GetElementInfo("h1", "block", "double");
                else if (line.Length < 20) 
                    info = _factory.GetElementInfo("h2", "block", "double");
                else if (char.IsWhiteSpace(line[0])) 
                    info = _factory.GetElementInfo("blockquote", "block", "double");
                else 
                    info = _factory.GetElementInfo("p", "block", "double");

                var element = new LightElementNode(info);
                element.AddChild(new LightTextNode(line.Trim()));
                body.AddChild(element);
            }
            return body;
        }
    }
}
