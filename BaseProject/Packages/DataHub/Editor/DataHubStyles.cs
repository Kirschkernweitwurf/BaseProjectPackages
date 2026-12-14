using System;
using Base.EditorUIPackage.Editor;
using UnityEditor;
using UnityEngine;

namespace Base.DataHubPackage.Editor
{
    /// <summary>
    /// What the Data Hub needs on top of the shared Base window look: its pane sizes, the flat table cells,
    /// the sidebar, the segmented tabs and the small icon buttons. Colors, rows, badges and the card all
    /// come from <see cref="EditorWindowStyles"/>.
    /// </summary>
    internal sealed class DataHubStyles : EditorWindowStyles
    {
        /// <summary>Side of the rounded accent tile with the initial in the sidebar's brand mark.</summary>
        internal const float BrandTileSize = 30f;

        /// <summary>Height of a button in a pane header.</summary>
        internal const float ButtonHeight = 22f;

        /// <summary>Space between a cell's edge and the control or text in it.</summary>
        internal const float CellPadding = 4f;

        /// <summary>Height of the bar with the value filter chips, shown while there are any.</summary>
        internal const float ChipBarHeight = 28f;

        /// <summary>Width the inspector panel starts at before the user drags it.</summary>
        internal const float DefaultInspectorWidth = 360f;

        /// <summary>Width the type tree starts at before the user drags it.</summary>
        internal const float DefaultTreeWidth = 210f;

        /// <summary>Height of the bar with the search field and the filter under a pane header.</summary>
        internal const float FilterBarHeight = 34f;

        /// <summary>Height of the header at the top of every pane, so their lines meet across the window.</summary>
        internal const float PaneHeaderHeight = 64f;

        /// <summary>Width of a square icon button.</summary>
        internal const float IconButtonWidth = 26f;

        /// <summary>Smallest width of any of the three panes.</summary>
        internal const float MinPaneWidth = 160f;

        /// <summary>Smallest height of the window.</summary>
        internal const float MinWindowHeight = 360f;

        /// <summary>Smallest width of the window, enough for three panes.</summary>
        internal const float MinWindowWidth = 820f;

        /// <summary>Space between the edge of a pane and its content.</summary>
        internal const float PanelPadding = 10f;

        /// <summary>Width of the red edge on a row with problems.</summary>
        internal const float ProblemEdgeWidth = 3f;

        /// <summary>Gap between a rounded row highlight and the pane edge.</summary>
        internal const float RowHighlightInset = 6f;

        /// <summary>Height of the line under the table with counts and the check result.</summary>
        internal const float StatusBarHeight = 24f;

        /// <summary>Width of a count stepper: minus, the number and plus.</summary>
        internal const float StepperWidth = 92f;

        private const int BrandCornerRadius = 8;
        private const int BrandFontSize = 15;
        private const string CellStyleName = "DataHubCell.";
        private const float ChipAlpha = 0.22f;
        private const int ChipPadding = 10;
        private const float DarkSidebarAlpha = 0.16f;
        private const float DropHighlightAlpha = 0.16f;
        private const int EyebrowFontSize = 9;
        private const float GridAlpha = 0.45f;
        private const int HeaderButtonPadding = 8;
        private const int IconButtonPadding = 4;
        private const float LightSidebarAlpha = 0.04f;
        private const string ObjectFieldButtonStyleName = "ObjectFieldButton";
        private const int PageTitleFontSize = 17;
        private const int SegmentCornerRadius = 5;
        private const float TreeSelectionAlpha = 0.28f;

        /// <summary>Fill of the sidebar and the side panel, a shade off the table so the panes read apart.</summary>
        internal static Color SidebarColor => EditorPalette.Pick(new Color(0f, 0f, 0f, DarkSidebarAlpha),
            new Color(0f, 0f, 0f, LightSidebarAlpha));

        /// <summary>The fill behind the table and the pages, a shade darker than the cards on it.</summary>
        internal static Color ContentColor => EditorPalette.Background;

        /// <summary>The faint vertical line between two table columns.</summary>
        internal static Color GridColor => EditorPalette.WithAlpha(EditorPalette.Separator,
            EditorPalette.Separator.a * GridAlpha);

        /// <summary>Fill of the selected line in the type tree.</summary>
        internal static Color TreeSelectionColor => EditorPalette.WithAlpha(EditorPalette.Accent, TreeSelectionAlpha);

        /// <summary>The initial on the brand tile, in the color that reads on the accent.</summary>
        internal GUIStyle BrandLetter { get; private set; }

        /// <summary>The rounded accent tile of the brand mark.</summary>
        internal GUIStyle BrandTile { get; private set; }

        /// <summary>One line of a check result, with its icon, wrapped when long.</summary>
        internal GUIStyle CheckLine { get; private set; }

        /// <summary>A value filter chip: a rounded pill in a light accent tint, with its text.</summary>
        internal GUIStyle Chip { get; private set; }

        /// <summary>The small accent line in capitals over a page title, which says where the page sits.</summary>
        internal GUIStyle Eyebrow { get; private set; }

        /// <summary>The bold title of a page.</summary>
        internal GUIStyle PageTitle { get; private set; }

        /// <summary>The dimmed line under a page title, cut with an ellipsis when it runs long.</summary>
        internal GUIStyle Subtitle { get; private set; }

        /// <summary>The rounded card the table sits on.</summary>
        internal GUIStyle TableCard { get; private set; }

        /// <summary>The asset count next to a table in the tree: small, dimmed and right-aligned.</summary>
        internal GUIStyle Count { get; private set; }

        /// <summary>The asset count next to the selected table in the tree, as bright as its label.</summary>
        internal GUIStyle CountSelected { get; private set; }

        /// <summary>A text cell: plain text at rest, a field under the mouse and while typing.</summary>
        internal GUIStyle CellText { get; private set; }

        /// <summary>A number cell, right-aligned so digits line up.</summary>
        internal GUIStyle CellNumber { get; private set; }

        /// <summary>A read-only number cell, dim like other details and right aligned like editable numbers.</summary>
        internal GUIStyle DetailNumber { get; private set; }

        /// <summary>An enum cell: plain text at rest, a field under the mouse. The arrow is drawn by hand.</summary>
        internal GUIStyle CellPopup { get; private set; }

        /// <summary>Rounded accent fill over a list while assets are dragged onto it.</summary>
        internal GUIStyle DropHighlight { get; private set; }

        /// <summary>Title of a column group, centered over its columns.</summary>
        internal GUIStyle GroupHeader { get; private set; }

        /// <summary>A button in a pane header with an icon and a label.</summary>
        internal GUIStyle HeaderButton { get; private set; }

        /// <summary>Column title for a centered column.</summary>
        internal GUIStyle HeaderCenter { get; private set; }

        /// <summary>The filled accent button in a pane header, for the main action.</summary>
        internal GUIStyle HeaderPrimaryButton { get; private set; }

        /// <summary>Column title for a right-aligned column.</summary>
        internal GUIStyle HeaderRight { get; private set; }

        /// <summary>A square button that only shows an icon, with a fill under the mouse.</summary>
        internal GUIStyle IconButton { get; private set; }

        /// <summary>A name that can be clicked to find its asset, lit in the accent under the mouse.</summary>
        internal GUIStyle LinkName { get; private set; }

        /// <summary>A white rounded fill, drawn tinted for a rounded highlight with no style of its own.</summary>
        internal GUIStyle RoundedFill { get; private set; }

        /// <summary>A small section label, like "In use" over a block of lists.</summary>
        internal GUIStyle SectionLabel { get; private set; }

        /// <summary>The label of a segment that is not active.</summary>
        internal GUIStyle Segment { get; private set; }

        /// <summary>The label of the active segment.</summary>
        internal GUIStyle SegmentOn { get; private set; }

        /// <summary>The raised fill of the active segment.</summary>
        internal GUIStyle SegmentThumb { get; private set; }

        /// <summary>The track behind the segments of a segmented control.</summary>
        internal GUIStyle SegmentTrack { get; private set; }

        /// <summary>The round picker button of Unity's object field, for an asset cell on a selected row.</summary>
        internal GUIStyle ObjectFieldButton { get; private set; }

        /// <summary>The number in the middle of a count stepper.</summary>
        internal GUIStyle StepperNumber { get; private set; }

        /// <summary>The parent part of a breadcrumb title, dimmed so the page name stands out.</summary>
        internal GUIStyle TitleDim { get; private set; }

        /// <inheritdoc/>
        protected override void Build()
        {
            base.Build();

            Count = EditorStyleUtility.PinTextColor(new GUIStyle(EditorStyles.miniLabel)
            {
                alignment = TextAnchor.MiddleRight
            }, EditorPalette.DimText);

            CountSelected = EditorStyleUtility.PinTextColor(new GUIStyle(Count), EditorPalette.Text);

            CellText = BuildCellField(EditorStyles.textField, TextAnchor.MiddleLeft);
            CellNumber = BuildCellField(EditorStyles.textField, TextAnchor.MiddleRight);
            DetailNumber = new GUIStyle(Detail)
            {
                alignment = TextAnchor.MiddleRight
            };
            CellPopup = BuildCellField(EditorStyles.popup, TextAnchor.MiddleLeft);

            // Unity keeps this style internal, so it comes from the skin by name.
            ObjectFieldButton = GUI.skin.FindStyle(ObjectFieldButtonStyleName) ?? EditorStyles.miniButton;
            StepperNumber = BuildCellField(EditorStyles.textField, TextAnchor.MiddleCenter);

            DropHighlight = BuildFill(EditorPalette.WithAlpha(EditorPalette.Accent, DropHighlightAlpha),
                EditorMetrics.CardCornerRadius);

            GroupHeader = AlignedHeader(TextAnchor.MiddleCenter);
            HeaderCenter = AlignedHeader(TextAnchor.MiddleCenter);
            HeaderRight = AlignedHeader(TextAnchor.MiddleRight);

            HeaderButton = BuildHeaderButton(SecondaryButton);
            HeaderPrimaryButton = BuildHeaderButton(PrimaryButton);

            IconButton = new GUIStyle
            {
                alignment = TextAnchor.MiddleCenter,
                imagePosition = ImagePosition.ImageOnly,
                padding = EditorStyleUtility.UniformPadding(IconButtonPadding),
                border = EditorStyleUtility.UniformPadding(EditorMetrics.CardCornerRadius),
                hover = { background = Textures.Rounded(EditorPalette.Hover, EditorMetrics.CardCornerRadius) },
                active =
                {
                    background = Textures.Rounded(EditorPalette.SelectionFill, EditorMetrics.CardCornerRadius)
                }
            };

            LinkName = EditorStyleUtility.PinTextColor(new GUIStyle(Name), EditorPalette.Text);
            LinkName.hover.textColor = EditorPalette.Accent;

            RoundedFill = BuildFill(Color.white, EditorMetrics.CardCornerRadius);

            SectionLabel = EditorStyleUtility.PinTextColor(new GUIStyle(EditorStyles.miniBoldLabel)
            {
                alignment = TextAnchor.MiddleLeft
            }, EditorPalette.DimText);

            Segment = EditorStyleUtility.PinTextColor(new GUIStyle(EditorStyles.label)
            {
                alignment = TextAnchor.MiddleCenter,
                clipping = TextClipping.Ellipsis
            }, EditorPalette.DimText);

            SegmentOn = EditorStyleUtility.PinTextColor(new GUIStyle(Segment)
            {
                fontStyle = FontStyle.Bold
            }, EditorPalette.SecondaryText);

            SegmentThumb = BuildFill(EditorPalette.Secondary, SegmentCornerRadius);
            SegmentTrack = BuildFill(EditorPalette.Field, SegmentCornerRadius);

            TitleDim = EditorStyleUtility.PinTextColor(new GUIStyle(Title)
            {
                fontStyle = FontStyle.Normal
            }, EditorPalette.DimText);

            BrandTile = BuildFill(EditorPalette.Accent, BrandCornerRadius);

            BrandLetter = EditorStyleUtility.PinTextColor(new GUIStyle(EditorStyles.boldLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = BrandFontSize
            }, EditorPalette.AccentText);

            CheckLine = EditorStyleUtility.PinTextColor(new GUIStyle(EditorStyles.label)
            {
                wordWrap = true,
                imagePosition = ImagePosition.ImageLeft
            }, EditorPalette.Text);

            Chip = EditorStyleUtility.PinTextColor(new GUIStyle(EditorStyles.miniLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(ChipPadding, ChipPadding, 0, 0),
                border = EditorStyleUtility.UniformPadding(EditorMetrics.PillCornerRadius),
                normal =
                {
                    background = Textures.Rounded(EditorPalette.WithAlpha(EditorPalette.Accent, ChipAlpha),
                        EditorMetrics.PillCornerRadius)
                },
                hover =
                {
                    background = Textures.Rounded(EditorPalette.WithAlpha(EditorPalette.Accent, ChipAlpha * 2f),
                        EditorMetrics.PillCornerRadius)
                }
            }, EditorPalette.Text);

            Chip.hover.textColor = EditorPalette.Text;

            Eyebrow = EditorStyleUtility.PinTextColor(new GUIStyle(EditorStyles.miniBoldLabel)
            {
                fontSize = EyebrowFontSize
            }, EditorPalette.Accent);

            PageTitle = EditorStyleUtility.PinTextColor(new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = PageTitleFontSize,
                clipping = TextClipping.Ellipsis
            }, EditorPalette.Text);

            TableCard = BuildFill(EditorPalette.Card, EditorMetrics.CardCornerRadius);

            Subtitle = new GUIStyle(Summary)
            {
                clipping = TextClipping.Ellipsis
            };
        }

        private static GUIStyle BuildHeaderButton(GUIStyle source) => new(source)
        {
            imagePosition = ImagePosition.ImageLeft,
            padding = new RectOffset(HeaderButtonPadding, HeaderButtonPadding, 0, 0),
            fixedHeight = ButtonHeight
        };

        private GUIStyle AlignedHeader(TextAnchor alignment) => EditorStyleUtility.PinTextColor(new GUIStyle(Header)
        {
            alignment = alignment
        }, EditorPalette.DimText);

        private GUIStyle BuildFill(Color color, int radius) => new()
        {
            border = EditorStyleUtility.UniformPadding(radius),
            normal = { background = Textures.Rounded(color, radius) }
        };

        // The editor's field look on hover and focus only. A table full of boxed fields reads as a form
        // rather than as data. The values are what the eye should find. Every cell takes the text field's
        // corner with a border to match, since the popup's own border leaves room for its arrow and would
        // stretch the rounded box into a blur.
        private GUIStyle BuildCellField(GUIStyle source, TextAnchor alignment)
        {
            int radius = Mathf.Max(1, EditorStyles.textField.border.left);

            // Renamed, because Unity 6 draws the editor's own field styles from its style sheet by name and
            // would put the box back whatever the background says.
            GUIStyle style = new(source)
            {
                name = CellStyleName + source.name,
                alignment = alignment,
                clipping = TextClipping.Clip,
                margin = new RectOffset(),
                border = EditorStyleUtility.UniformPadding(radius)
            };

            style.normal.background = null;
            style.normal.scaledBackgrounds = Array.Empty<Texture2D>();
            style.hover.background = Textures.Rounded(EditorPalette.Field, radius);
            style.hover.scaledBackgrounds = Array.Empty<Texture2D>();

            return EditorStyleUtility.PinTextColor(style, EditorPalette.Text);
        }
    }
}