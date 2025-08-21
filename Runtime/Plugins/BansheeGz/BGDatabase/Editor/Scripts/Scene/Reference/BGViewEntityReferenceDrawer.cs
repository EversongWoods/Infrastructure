using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [CustomPropertyDrawer(typeof( BGViewEntityReference), true)]
    public class BGViewEntityReferenceDrawer : BGViewReferenceDrawer
    {
         public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (!BGRepo.DefaultRepoLoaded) BGRepo.Load();

            var isBase = IsBase(property);

            var entityProp1 = property.FindPropertyRelative("entityIdKey1");
            var entityProp2 = property.FindPropertyRelative("entityIdKey2");
            var metaProp1 = property.FindPropertyRelative("metaIdKey1");
            var metaProp2 = property.FindPropertyRelative("metaIdKey2");

            BGMetaView view = null;
            EditorGUI.BeginProperty(position, label, property);
            try
            {
                if (isBase)
                {
                    view = ShowView(new Rect(position) { height = EditorGUIUtility.singleLineHeight }, property, label, () =>
                    {
                        ChangeEntity(metaProp1, metaProp2, entityProp1, entityProp2, null);
                    });
                }
                else if (!ExtractView(position, property, ref view)) return;

                using (BGUsingEditor.DisableGUI(view == null))
                {
                    Rect entityRect;
                    if (isBase)
                    {
                        entityRect = new Rect(position) { y = position.y + EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing, height = EditorGUIUtility.singleLineHeight };
                        entityRect = EditorGUI.PrefixLabel(entityRect, new GUIContent(" "));
                    }
                    else entityRect = EditorGUI.PrefixLabel(position, label);

                    BGEntity entity = null;
                    if (view != null)
                    {
                        var metaId = new BGId(metaProp1.longValue, metaProp2.longValue);
                        if (!metaId.IsEmpty)
                        {
                            var meta = BGRepo.I.GetMeta(metaId);
                            if (meta != null)
                            {
                                var entityId = new BGId(entityProp1.longValue, entityProp2.longValue);
                                if (!entityId.IsEmpty) entity = meta.GetEntity(entityId);
                            }
                        }
                    }

                    if (GUI.Button(entityRect, entity == null ? "[None]" : BGEditorUtility.GetEntityName(entity), entity == null ? BGStyle.ButtonError : BGStyle.Button))
                    {
                        if (BGEntityNavigation.OnNavigationButtonPressed(entity, BGEntityNavigation.EffectOrigin.RefField)) return;
                        BGMetaManagerA.SelectEntity(e => ChangeEntity(metaProp1, metaProp2, entityProp1, entityProp2, e), m => view.Mappings.IsIncluded(m.Id), entity?.Meta, entity);
                    }

                    /*
                    var oldEnabled = GUI.enabled;
                    GUI.enabled = true;
                    BGEntityDragNDrop.DragArea(GUILayoutUtility.GetLastRect(), newEntity =>
                    {
                        var metaChanged = meta == null || meta.Id != newEntity.MetaId;
                        if (metaChanged)
                        {
                            MemberInfo notUsed = null;
                            var reference = BGMetaReferenceDrawer.GetTargetObjectOfProperty(property, ref notUsed) as BGEntityReference;
                            if (!reference.MetaIdConstraint.IsEmpty && newEntity.MetaId != reference.MetaIdConstraint)
                            {
                                BGEditorUtility.ShowInfo("Can not assign this entity because it has wrong meta");
                                return;
                            }

                            Undo.RecordObject(entityProp.serializedObject.targetObject, "");
                            entityProp.stringValue = newEntity.Id.ToString();
                            property.FindPropertyRelative("metaId").stringValue = newEntity.MetaId.ToString();
                            entityProp.serializedObject.ApplyModifiedProperties();
                        }
                        else ChangeEntity(entityProp, newEntity);
                    });
                    GUI.enabled = oldEnabled;
                */
                }
            }
            finally
            {
                EditorGUI.EndProperty();
            }
            BGEntityNavigation.ProcessEffect(BGEntityNavigation.EffectOrigin.RefField);
        }

        internal static void ChangeEntity(SerializedProperty metaProp1,SerializedProperty metaProp2, 
            SerializedProperty entityProp1,SerializedProperty entityProp2, BGEntity e)
        {
            Undo.RecordObject(entityProp1.serializedObject.targetObject, "entity changed");
            if (e == null)
            {
                metaProp1.longValue = 0;
                metaProp2.longValue = 0;
                entityProp1.longValue = 0;
                entityProp2.longValue = 0;
            }
            else
            {
                e.MetaId.ToLongKeys(out var metaKey1, out var metaKey2);
                metaProp1.longValue = metaKey1;
                metaProp2.longValue = metaKey2;
                e.Id.ToLongKeys(out var entityKey1, out var entityKey2);
                entityProp1.longValue = entityKey1;
                entityProp2.longValue = entityKey2;
            }
            entityProp1.serializedObject.ApplyModifiedProperties();
        }


        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (IsBase(property))
            {
                var lineCount = 2;
                return EditorGUIUtility.singleLineHeight * lineCount + EditorGUIUtility.standardVerticalSpacing * (lineCount - 1);
            }

            return EditorGUIUtility.singleLineHeight;
        }

        private static bool IsBase(SerializedProperty property) => property.type.StartsWith("BGViewEntityReference");
        
        protected static bool ExtractView(Rect position, SerializedProperty property, ref BGMetaView view)
        {
            MemberInfo field = null;
            var eRef = BGMetaReferenceDrawer.GetTargetObjectOfProperty(property, ref field) as BGViewReference;
            if (eRef==null)
            {
                GUI.Label(position, "Can not retrieve BGViewReference", BGStyle.Attention);
                return false;
            }

            var viewId = eRef.ViewIdConstraint;
            if (viewId.IsEmpty)
            {
                GUI.Label(position, "ViewIdConstraint is not provided", BGStyle.Attention);
                return false;
            }

            view = BGRepo.I.GetView(viewId);
            if (view == null)
            {
                GUI.Label(position, "View with id=" + viewId + " is not found", BGStyle.Attention);
                return false;
            }

            return true;
        }
    }
}