/*
<copyright file="BGLiveUpdateUrlsTable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGLiveUpdateUrlsTable : BGTableView<BGLiveUpdateUrl>
    {
        private float urlWidth = 200;
        private float formatWidth = 100;
        private float metaWidth = 100;
        private float httpParamsWidth = 110;
        private float httpHeadersWidth = 100;
        private float methodWidth = 100;

        private readonly List<BGMetaEntity> metas = new List<BGMetaEntity>();

        public BGLiveUpdateUrlsTable(BGLiveUpdateUrls urls) : base("URLs", null)
        {
            BGRepo.I.ForEachMeta(meta => metas.Add(meta));

            Add(new ColumnString("URL", item => item.URL, (item, value) => item.URL = value)
            {
                GetWidth = () => urlWidth,
                SetWidth = f => urlWidth = f,
                Tooltip = () => "URL with protocol, i.e. http://some-server.com[:someport]",
            });
            Add(new Column("Format")
            {
                Gui = (item, context) => item.URLType = (BGLiveUpdateUrlTypeEnum)EditorGUILayout.EnumPopup(item.URLType, BGStyle.CellPopup, context.Options),
                GetWidth = () => formatWidth,
                SetWidth = f => formatWidth = f
            });
            Add(new Column("Meta")
            {
                Gui = (item, context) =>
                {
                    var metaNames = new List<string>(metas.Count + 1) { "[NotSet]" };
                    metaNames.AddRange(metas.ConvertAll(meta => meta.Name));
                    var index = 0;
                    if (!string.IsNullOrEmpty(item.MetaId))
                    {
                        var id = BGId.Parse(item.MetaId);
                        var meta = BGRepo.I.GetMeta(id);
                        if (meta != null)
                        {
                            var indexOf = metas.IndexOf(meta);
                            if (indexOf != -1) index = indexOf + 1;
                        }
                    }

                    var newIndex = EditorGUILayout.Popup(index, metaNames.ToArray(), BGStyle.CellPopup, context.Options);
                    if (index != newIndex)
                    {
                        if (newIndex == 0) item.MetaId = null;
                        else item.MetaId = metas[newIndex - 1].Id.ToString();
                    }
                },
                GetWidth = () => metaWidth,
                SetWidth = f => metaWidth = f
            });
            Add(new Column("HTTP method")
            {
                Gui = (url, context) => url.HttpMethod = (BGLiveUpdateHttpMethodEnum)EditorGUILayout.EnumPopup(url.HttpMethod, BGStyle.CellPopup, context.Options),
                GetWidth = () => methodWidth,
                SetWidth = f => methodWidth = f
            });
            Add(new ColumnWithButton("HTTP parameters", () => BGStyle.CellButtonLB, url => "[" + (url.HttpParameters?.Count.ToString() ?? "0") + "]", url =>
            {
                var table = new BGLiveUpdateHttpParametersTable(url);
                BGPopup.Popup("HTTP parameters", 400, 300, popup => table.Gui());
            })
            {
                GetWidth = () => httpParamsWidth,
                SetWidth = w => httpParamsWidth = w,
                Tooltip = () => "HTTP parameters for HTTP request (disabled for Default HTTP method)",
                IsDisabled = url => url.HttpMethod == BGLiveUpdateHttpMethodEnum.Default 
            });
            Add(new ColumnWithButton("HTTP headers", () => BGStyle.CellButtonLB, url => "[" + (url.HttpHeaders?.Count.ToString() ?? "0") + "]", url =>
            {
                var table = new BGLiveUpdateHttpHeadersTable(url);
                BGPopup.Popup("HTTP headers", 400, 300, popup => table.Gui());
            })
            {
                GetWidth = () => httpHeadersWidth,
                SetWidth = w => httpHeadersWidth = w,
                Tooltip = () => "HTTP headers for HTTP request (disabled for Default HTTP method)",
                IsDisabled = url => url.HttpMethod == BGLiveUpdateHttpMethodEnum.Default 
            });
            Add(new ColumnWithButton("D", () => BGStyle.ButtonDelete, field => "", item =>
            {
                urls.DeleteUrl(urls.urls.IndexOf(item));
                GUIUtility.ExitGUI();
            })
            {
                GetWidth = () => BGEditorUtility.MinRowHeight
            });

            OnAdd = () =>
            {
                urls.AddUrl();
                GUIUtility.ExitGUI();
            };

            Provider = () => urls.urls;
        }

        /*
        public class BGLiveUpdateUrlItem : BGObjectI
        {
            private readonly BGLiveUpdateUrl item;
            private readonly BGId id;

            public BGId Id => id;

            public BGLiveUpdateUrl Item => item;

            public BGLiveUpdateUrlItem(BGLiveUpdateUrl item)
            {
                this.item = item;
                id = BGId.NewId;
            }
        }
    */
    }
}