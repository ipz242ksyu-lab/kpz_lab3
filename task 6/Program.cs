using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab2_Flyweight
{
    public abstract class LightNode
    {
        public abstract string OuterHTML();
    }

    public class LightTextNode : LightNode
    {
        private string _text;
        public LightTextNode(string text) => _text = text;
        public override string OuterHTML() => _text;
    }

    public class LightElementInfo
    {
        public string TagName { get; }
        public string DisplayType { get; }
        public string ClosingType { get; }

        public LightElementInfo(string tagName, string displayType, string closingType)
        {
            TagName = tagName;
            DisplayType = displayType;
            ClosingType = closingType;
        }
    }

    public class FlyweightFactory
    {
        private Dictionary<string, LightElementInfo> _elements = new Dictionary<string, LightElementInfo>();

        public LightElementInfo GetElementInfo(string tagName, string displayType, string closingType)
        {
            string key = $"{tagName}_{displayType}_{closingType}";
            if (!_elements.ContainsKey(key))
            {
                _elements[key] = new LightElementInfo(tagName, displayType, closingType);
            }
            return _elements[key];
        }
    }

    public class LightElementNode : LightNode
    {
        private LightElementInfo _info; 
        private List<LightNode> _children = new List<LightNode>();

        public LightElementNode(LightElementInfo info) => _info = info;

        public void AddChild(LightNode node) => _children.Add(node);

        public override string OuterHTML()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"<{_info.TagName}>");
            foreach (var child in _children) sb.Append(child.OuterHTML());
            sb.Append($"</{_info.TagName}>");
            return _info.DisplayType == "block" ? sb.ToString() + "\n" : sb.ToString();
        }
    }
}