using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGAddonManagerMinify : BGAddonManagerA
    {
        private BGTabbedViewCompact tabbedView;

        public override BGView GetView() => new BGPaneMinify();
    }
}