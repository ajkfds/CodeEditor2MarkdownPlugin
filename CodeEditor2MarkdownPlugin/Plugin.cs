using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pluginMarkdown
{
    public class Plugin : CodeEditor2Plugin.IPlugin
    {
        public bool Register()
        {
            // register filetype
            FileTypes.MarkdownFile fileType = new FileTypes.MarkdownFile();
            CodeEditor2.Global.FileTypes.Add(fileType.ID, fileType);

            // The node for this file type: the data layer no longer creates
            // nodes (it must not name the UI), so each plugin registers its own.
            CodeEditor2.NavigatePanel.NavigateNodeFactory.Register<Data.MarkdownFile>(
                file => new NavigatePanel.MarkdownFileNode(file));
            return true;
        }

        public bool Initialize()
        {
            return true;
        }

        public string Id { get { return "Markdown"; } }
    }
}
