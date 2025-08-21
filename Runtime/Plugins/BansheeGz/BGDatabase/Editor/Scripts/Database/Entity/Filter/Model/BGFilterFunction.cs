/*
<copyright file="BGFilterFunction.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public partial class BGFilterFunction : BGFilterFunctionA, ISerializationCallbackReceiver
    {
        //do not make read only!
        [SerializeField] private string FieldIdString;
        [SerializeField] private string OperatorType;
        [SerializeField] private string OperatorConfig;

        private BGId fieldId;

        public BGId FieldId
        {
            get => fieldId;
            set
            {
                if (fieldId == value) return;
                fieldId = value;
            }
        }

        private BGFilterOperatorA @operator;

        public BGFilterOperatorA Operator
        {
            get => @operator;
            set
            {
                if (Equals(@operator, value)) return;
                @operator = value;
            }
        }


        /*
        [SerializeField] private string value;

        public string Value
        {
            get { return value; }
            set
            {
                if (string.Equals(this.value, value)) return;
                this.value = value;
            }
        }
        */

        public BGField Field => BGRepo.I.GetMeta(Root.MetaId).GetField(FieldId, false);

        public override string Name
        {
            get
            {
                var error = Error;
                if (error != null) return "error";
                var field = Root.Meta.GetField(FieldId, false);
                return (field == null ? "[no field]" : field.Name) + " " + (Operator == null ? "[no operator]" : Operator.ToString(this));
            }
        }

        public override string Error
        {
            get
            {
                var metaId = Root.MetaId;
                if (metaId.IsEmpty) return "Meta id is not defined";
                if (FieldId.IsEmpty) return "Field id is not defined";
                if (Operator == null) return "Operator is not defined";

                var meta = BGRepo.I.GetMeta(metaId);
                if (meta == null) return "Meta is not found. Id=" + metaId;
                if (!meta.HasField(FieldId)) return "Field is not found. Meta=" + meta.Name + " field Id=" + FieldId;
                // var field = meta.GetField(FieldId);
                var operatorError = Operator.GetError(this);
                if (operatorError != null) return "Operator error: " + operatorError;
                return null;
            }
        }


        public BGFilterFunction()
        {
        }

        public BGFilterFunction(BGFilterFunction other)
        {
            fieldId = other.fieldId;
            FieldIdString = other.fieldId.ToString();
            if (other.Operator != null)
            {
                // BGFilterOperatorA.Create(other.Operator.GetType());
                @operator = BGFilterOperatorA.Create(other.Operator.GetType());
                @operator.ConfigFromString(other.Operator.ConfigToString());
            }
        }

        public List<BGEntity> Filter(List<BGEntity> entities) => Operator.Filter(entities, this);


        public void OnBeforeSerialize()
        {
            FieldIdString = FieldId.ToString();
            if (Operator != null)
            {
                OperatorType = Operator.GetType().FullName;
                OperatorConfig = Operator.ConfigToString();
            }
            else OperatorType = null;
        }

        public void OnAfterDeserialize()
        {
            FieldId = new BGId(FieldIdString);
            if (!string.IsNullOrEmpty(OperatorType))
                try
                {
                    Operator = BGFilterOperatorA.Create(BGUtil.GetType(OperatorType));
                    Operator.ConfigFromString(OperatorConfig);
                }
                catch
                {
                    //ignore
                }
        }

        public override string ToString() => Error ?? Field.Name + " " + (Operator == null ? "[no operator]" : Operator.ToString(this));
    }
}