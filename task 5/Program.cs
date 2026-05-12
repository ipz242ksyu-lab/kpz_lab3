using System;
using System.Collections.Generic;
using System.Text;

namespace Lab2_Composite
{
    public abstract class LightNode
    {
        public abstract string OuterHTML();
        public abstract string InnerHTML();
    }

    public class LightTextNode : LightNode
    {
        private string _text;

        public LightTextNode(string text)
        {
            _text = text;
        }

        public override string OuterHTML() => _text;
        public override string InnerHTML() => _text;
    }

    public class LightElementNode : LightNode
    {
        private string _tagName;
        private string _displayType;
        private string _closingType; 
        private List<string> _cssClasses = new List<string>();
        private List<LightNode> _children = new List<LightNode>();

        public LightElementNode(string tagName, string displayType, string closingType, List<string> cssClasses = null)
        {
            _tagName = tagName;
            _displayType = displayType;
            _closingType = closingType;
            if (cssClasses != null) _cssClasses = cssClasses;
        }

        public void AddChild(LightNode node)
        {
            _children.Add(node);
        }

        public override string InnerHTML()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var child in _children)
            {
                sb.Append(child.OuterHTML());
            }
            return sb.ToString();
        }

        public override string OuterHTML()
        {
            StringBuilder sb = new StringBuilder();
            string classes = _cssClasses.Count > 0 ? $" class=\"{string.Join(" ", _cssClasses)}\"" : "";

            sb.Append($"<{_tagName}{classes}");

            if (_closingType == "single")
            {
                sb.Append(" />");
            }
            else
            {
                sb.Append(">");
                sb.Append(InnerHTML());
                sb.Append($"</{_tagName}>");
            }

            return _displayType == "block" ? sb.ToString() + "\n" : sb.ToString();
        }

        public int ChildrenCount => _children.Count;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Завдання 5: Компонувальник (LightHTML) ===\n");

            var listContainer = new LightElementNode("div", "block", "double", new List<string> { "container", "p-4" });
            var title = new LightElementNode("h1", "block", "double");
            title.AddChild(new LightTextNode("Мій список справ:"));

            var list = new LightElementNode("ul", "block", "double", new List<string> { "todo-list" });

            var item1 = new LightElementNode("li", "block", "double");
            item1.AddChild(new LightTextNode("Вивчити шаблони проєктування"));

            var item2 = new LightElementNode("li", "block", "double");
            item2.AddChild(new LightTextNode("Здати лабораторну роботу №2"));

            var separator = new LightElementNode("hr", "block", "single");

            list.AddChild(item1);
            list.AddChild(item2);

            listContainer.AddChild(title);
            listContainer.AddChild(list);
            listContainer.AddChild(separator);

            Console.WriteLine("--- Повний OuterHTML сторінки: ---");
            Console.WriteLine(listContainer.OuterHTML());

            Console.WriteLine("\n--- Тільки InnerHTML списку (ul): ---");
            Console.WriteLine(list.InnerHTML());

            Console.WriteLine($"\nКількість дочірніх елементів у контейнері: {listContainer.ChildrenCount}");

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}