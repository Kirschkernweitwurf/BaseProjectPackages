namespace Base.DataHubPackage.Editor
{
    /// <summary>What the user asked of a <see cref="DataTextBox"/> during one event.</summary>
    internal enum EDataTextBoxResult : byte
    {
        /// <summary>Still typing.</summary>
        Editing = 0,

        /// <summary>Enter or the focus went elsewhere: write the text.</summary>
        Commit = 1,

        /// <summary>Escape: drop the text and keep the value.</summary>
        Cancel = 2,

        /// <summary>Tab: write the text and go on to the next value.</summary>
        CommitNext = 3,

        /// <summary>Shift+Tab: write the text and go back to the value before.</summary>
        CommitPrevious = 4
    }
}