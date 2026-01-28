using Markdig;
using System;

namespace JournalApp.Services
{
    public class MarkdownService
    {
        private readonly MarkdownPipeline _pipeline;

        public MarkdownService()
        {
            _pipeline = new MarkdownPipelineBuilder()
                .UseAdvancedExtensions()
                .UseEmojiAndSmiley()
                .UseTaskLists()
                .UsePipeTables()
                .UseGridTables()
                .Build();
        }

        public string ConvertToHtml(string markdown)
        {
            if (string.IsNullOrEmpty(markdown))
                return string.Empty;

            return Markdown.ToHtml(markdown, _pipeline);
        }

        public string ConvertToPlainText(string markdown)
        {
            if (string.IsNullOrEmpty(markdown))
                return string.Empty;

            // Convert to HTML first, then strip HTML tags for plain text
            var html = ConvertToHtml(markdown);
            
            // Simple HTML tag removal
            var plainText = System.Text.RegularExpressions.Regex.Replace(html, "<[^>]*>", "");
            
            // Decode HTML entities
            plainText = System.Net.WebUtility.HtmlDecode(plainText);
            
            return plainText.Trim();
        }
    }
}
