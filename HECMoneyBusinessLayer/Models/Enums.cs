using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer.Models
{
    public enum RecordStates
    {
        no_change=0, new_record=1, updated_record=2, need_clearcache=64
    }

    public interface IEnumObject
    {
        
        public int Id { get;  }
        public string Name { get; }
        public string DisplayName { get;  }
    }
    public abstract class EnumObject<T> : IComparable
    {
        protected static T[] _List = null;
        public int Id { get; protected set; }
        public string Name { get; protected set; }
        public string DisplayName { get; protected set; }
        
        public int CompareTo(object? obj)
        {
            EnumObject<T> o = obj as EnumObject<T>;
            if (o != null)
                return this.Id.CompareTo(o.Id);
            else
                return -1;
        }
    }
    public class OperationState : EnumObject<OperationState>
    {
        
        public enum Enum
        {
            not_pointed = 0,
            pointed = 1,
            reconciled = 2
        }
        
        public Enum EnumValue { get { return (Enum)Id; } }

        public static new OperationState[] List
        {
            get
            {
                if (_List == null)
                {
                    _List = new OperationState[3];
                    _List[0] = new OperationState { Id = 0, Name = "not_pointed", DisplayName = "Not Pointed" };
                    _List[1] = new OperationState { Id = 1, Name = "pointed", DisplayName = "Pointed" };
                    _List[2] = new OperationState { Id = 2, Name = "reconciled", DisplayName = "Reconciled" };

                }
                return _List;
            }
        }
        public static OperationState Get(int id)
        {
            if (id >=0 && id <=2)
                return List[id];
            else
                return null;
        }

        public static OperationState not_pointed { get { return List[(int)OperationState.Enum.not_pointed]; } }
        public static OperationState pointed { get { return List[(int)OperationState.Enum.pointed]; } }
        public static OperationState reconciled { get { return List[(int)OperationState.Enum.reconciled]; } }

        public override string ToString()
        {
            return Name;
        }
    }

    public class OperationType : EnumObject<OperationType>
    {
        private  static OperationType[] _List = null;
        public enum Enum
        {
            credit = 2, debit = 1, transferto = 3, transferfrom=4
        }


        public Enum EnumValue {  get { return (Enum)Id;  } }

        public static new OperationType[] List
        {
            get
            {
                if(_List == null)
                {
                    _List = new OperationType[5];
                    _List[1] = new OperationType { Id = 1, Name = "debit", DisplayName = "Debit" };
                    _List[2] = new OperationType { Id = 2, Name = "credit", DisplayName = "Credit" };
                    _List[3] = new OperationType { Id = 3, Name = "transferto", DisplayName = "Transfer To" };
                    _List[4] = new OperationType { Id = 4, Name = "transferfrom", DisplayName = "Transfer To" };

                }
                return _List;
            }
        }
        public static OperationType Get(int id)
        {
            if (id >= 1 && id <= 4)
                return List[id];
            else
                return null;
        }

        public static OperationType debit {  get { return List[(int)OperationType.Enum.debit]; } }
        public static OperationType credit { get { return List[(int)OperationType.Enum.credit]; } }
        public static OperationType transferto { get { return List[(int)OperationType.Enum.transferto]; } }
        public static OperationType transferfrom { get { return List[(int)OperationType.Enum.transferfrom]; } }

        public bool IsTransfer {  get { return EnumValue == Enum.transferfrom || EnumValue == Enum.transferto; } }
        public override string ToString()
        {
            return Name;
        }
    }
}
