/*
<copyright file="BGCalcNodeView.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcNodeView : Node
    {
        private readonly BGCalcUnitI unit;
        private readonly BGCalcGraphView graph;

        public BGCalcUnitI Unit => unit;

        public BGCalcGraphView Graph => graph;

        protected virtual string Title => unit.Title;

        public BGCalcNodeView(BGCalcGraphView graph, BGCalcUnitI unit) : base()
        {
            this.graph = graph;
            this.unit = unit;

            //This was a big part of the issue, right here. In custom nodes, this doesn't get called automatically.
            //Short of supplying your own stylesheet that covers all the bases, this needs to be explicitly called to give a node visible attributes.
            UseDefaultStyling();

            // var contents = this.Q<VisualElement>("contents");


            /*
            Button contentsButton = new Button(() => { Debug.Log("Clicked!"); });
            contentsButton.text = contentsButton.name = "Test Button";
            contents.Add(contentsButton);
            */

            title = Title;

            SetPosition(new Rect(unit.Position, Vector2.one));

            //public vars
            AddPublicVars();

            //ports
            AddPorts();


            MarkDirtyRepaint();
        }

        protected void AddPorts()
        {
            AddPorts(true, unit.InControls);
            AddPorts(true, unit.InValues);
            AddPorts(false, unit.OutControls);
            AddPorts(false, unit.OutValues);
        }

        protected void AddPublicVars()
        {
            if (unit.GetVars() == null || unit.GetVars().Count == 0) return;
            for (var i = 0; i < unit.GetVars().Count; i++)
            {
                var variable = unit.GetVars().Variables[i];
                if (!variable.TypeCode.SupportDefaultValue) continue;
                var label = unit.GetPublicVarLabel(variable.Id);
                if (label == null) continue;
                AddPublicVar(label, variable);
            }
        }

        protected void AddPublicVar(string label, BGCalcVarLite variable)
        {
            var box = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    marginLeft = 10
                },
                name = variable.Id.ToString()
            };
            box.Add(new Label(label)
            {
                style =
                {
                    marginTop = 4
                }
            });
            var editor = BGCalcTypeCodeControlFactory.Create(variable.TypeCode, variable.Value, o => variable.Value = o, IsDelayed(variable));

            box.Add(editor);
            inputContainer.Add(box);
        }

        protected virtual bool IsDelayed(BGCalcVarLite variable) => false;

        protected void RemovePublicVar(byte varId)
        {
            var e = inputContainer.Q<VisualElement>(varId.ToString());
            if (e == null) return;
            inputContainer.Remove(e);
            MarkDirtyRepaint();
        }

        protected void AddPorts<T>(bool inbound, List<T> ports) where T : BGCalcPortI
        {
            if (inbound)
                foreach (var port in ports)
                    AddInputPort(port);
            else
                foreach (var port in ports)
                    AddOutputPort(port);
        }

        public void AddOutputPort<T>(T port, int index = -1) where T : BGCalcPortI
        {
            var portView = new BGCalcPortView(this, port);

            if (index < 0) outputContainer.Add(portView);
            else outputContainer.Insert(index, portView);
        }

        public void AddInputPort<T>(T port, int index = -1) where T : BGCalcPortI
        {
            var portView = new BGCalcPortView(this, port);
            if (index < 0) inputContainer.Add(portView);
            else inputContainer.Insert(index, portView);
        }

        public BGCalcPortView FindPort(Predicate<BGCalcPortView> filter)
        {
            if (FindPort(inputContainer, filter, out var result1)) return result1;
            if (FindPort(outputContainer, filter, out var result2)) return result2;
            return null;
        }

        public List<BGCalcPortView> FindPorts(Predicate<BGCalcPortView> filter)
        {
            var result = new List<BGCalcPortView>();
            FindPorts(inputContainer, filter, result);
            FindPorts(outputContainer, filter, result);
            return result;
        }


        private static void FindPorts(VisualElement container, Predicate<BGCalcPortView> filter, List<BGCalcPortView> result)
        {
            for (var i = 0; i < container.childCount; i++)
            {
                var child = container[i];
                if (!(child is BGCalcPortView port)) continue;
                if (filter != null && !filter(port)) continue;
                result.Add(port);
            }
        }

        private static bool FindPort(VisualElement container, Predicate<BGCalcPortView> filter, out BGCalcPortView findPort)
        {
            for (var i = 0; i < container.childCount; i++)
            {
                var child = container[i];
                if (!(child is BGCalcPortView childTyped)) continue;
                if (filter != null && !filter(childTyped)) continue;
                findPort = childTyped;
                return true;
            }

            findPort = null;
            return false;
        }

        public override string ToString()
        {
            return Unit.Title + ' ' + base.ToString();
        }

        public virtual void Release()
        {
        }
    }
}