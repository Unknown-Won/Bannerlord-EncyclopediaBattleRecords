using System;
using System.Collections.Generic;
using System.Linq;

using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;
using Bannerlord.UIExtenderEx.ViewModels;

using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.List;
using TaleWorlds.Library;

namespace EncyclopediaBattleRecords
{
    /// <summary>
    /// The list page's sorted-column header (the game's SortedValueLabel). Encyclopedia Filters Extended narrows it to one
    /// column's width on the hero list when it shows extra columns, and the game's 32-point header text then runs into them.
    /// With that mod enabled, this mod's own hero sorts use its column headers' size there (18, 6 lower to share their line);
    /// every other sort, list and setup keeps the game's look.
    /// </summary>
    [ViewModelMixin]
    public sealed class SortHeaderMixin : BaseViewModelMixin<EncyclopediaListSortControllerVM>
    {
        public const int GameFontSize = 32; // Encyclopedia.ItemList.SortedTitle
        public const int ColumnFontSize = 18;
        public const float ColumnMarginTop = 6f;

        /// <summary>Read once, after every module's assembly has loaded (no list page opens before that).</summary>
        private static readonly Lazy<bool> FiltersExtendedLoaded = new Lazy<bool>(() => AppDomain.CurrentDomain.GetAssemblies()
            .Any(a => a.GetName().Name.StartsWith("Bannerlord.EncyclopediaFilters", StringComparison.Ordinal)));

        public SortHeaderMixin(EncyclopediaListSortControllerVM vm) : base(vm)
        {
            vm.PropertyChangedWithValue += OnViewModelChanged;
        }

        [DataSourceProperty]
        public int EncyclopediaBattleRecordsHeaderFontSize => IsShrunk ? ColumnFontSize : GameFontSize;

        [DataSourceProperty]
        public float EncyclopediaBattleRecordsHeaderMarginTop => IsShrunk ? ColumnMarginTop : 0f;

        private bool IsShrunk
        {
            get
            {
                try
                {
                    return FiltersExtendedLoaded.Value
                        && HeroSortPatch.IsOwnComparer(ViewModel?.SortSelection?.SelectedItem?.Comparer?.SortController?.Comparer);
                }
                catch (Exception e)
                {
                    Log.Error("SortHeaderMixin", e);
                    return false;
                }
            }
        }

        /// <summary>The game sets SortedValueLabelText whenever the Sort By choice changes.</summary>
        private void OnViewModelChanged(object sender, PropertyChangedWithValueEventArgs e)
        {
            if (e.PropertyName == nameof(EncyclopediaListSortControllerVM.SortedValueLabelText))
            {
                OnPropertyChanged(nameof(EncyclopediaBattleRecordsHeaderFontSize));
                OnPropertyChanged(nameof(EncyclopediaBattleRecordsHeaderMarginTop));
            }
        }

        public override void OnFinalize()
        {
            if (ViewModel != null)
            {
                ViewModel.PropertyChangedWithValue -= OnViewModelChanged;
            }

            base.OnFinalize();
        }
    }

    /// <summary>Binds the sorted-column header's text size and top margin to SortHeaderMixin.</summary>
    [PrefabExtension("EncyclopediaItemList", XPath)]
    public sealed class SortHeaderPrefab : PrefabExtensionSetAttributePatch
    {
        public const string XPath = "descendant::TextWidget[@Id='SortedValueLabel']";

        public override List<Attribute> Attributes => new List<Attribute>
        {
            new Attribute("Brush.FontSize", "@EncyclopediaBattleRecordsHeaderFontSize"),
            new Attribute("MarginTop", "@EncyclopediaBattleRecordsHeaderMarginTop"),
        };
    }
}
