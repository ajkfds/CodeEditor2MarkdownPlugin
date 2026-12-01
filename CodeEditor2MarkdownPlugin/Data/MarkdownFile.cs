using Avalonia.Threading;
using CodeEditor2.CodeEditor;
using CodeEditor2.CodeEditor.Parser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pluginMarkdown.Data
{
    public class MarkdownFile : CodeEditor2.Data.TextFile
    {
        public static new async Task<MarkdownFile> CreateAsync(string relativePath, CodeEditor2.Data.Project project)
        {
            string name;
            if (relativePath.Contains(System.IO.Path.DirectorySeparatorChar))
            {
                name = relativePath.Substring(relativePath.LastIndexOf(System.IO.Path.DirectorySeparatorChar) + 1);
            }
            else
            {
                name = relativePath;
            }
            MarkdownFile fileItem = new MarkdownFile()
            {
                Project = project,
                RelativePath = relativePath,
                Name = name
            };

            await fileItem.FileCheckAsync();
            if (fileItem.CodeDocument == null) System.Diagnostics.Debugger.Break();
            return fileItem;
        }



        public override DocumentParser CreateDocumentParser(DocumentParser.ParseModeEnum parseMode, System.Threading.CancellationToken? token)
        {
            if(parseMode==DocumentParser.ParseModeEnum.EditParse) StartAsyncPreviewUpdate();
            return new Parser.Parser(this, parseMode,token);
        }

        public override async Task AcceptParsedDocumentAsync(CodeEditor2.CodeEditor.Parser.DocumentParser parser)
        {
            await base.AcceptParsedDocumentAsync(parser);
        }
        public override async Task SaveAsync()
        {
            await base.SaveAsync();
            StartAsyncPreviewUpdate();
        }

        /// <summary>
        /// Asks the file's node to refresh the preview.
        /// </summary>
        /// <remarks>
        /// The data layer no longer holds a node reference (it must not name the
        /// UI), so the node is looked up through the factory the plugin registered.
        /// The lookup is by weak reference, so a file whose node is gone simply
        /// skips the refresh.
        /// </remarks>
        private void StartAsyncPreviewUpdate()
        {
            Dispatcher.UIThread.InvokeAsync(
            new Action(async () =>
            {
                if (CodeEditor2.NavigatePanel.NavigateNodeFactory.GetNode(this)
                    is NavigatePanel.MarkdownFileNode node)
                {
                    await node.UpdatePreView();
                }
            })
            );
        }
    }
}
