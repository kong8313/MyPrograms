namespace Confirmit.NetCore.Cati.TestFramework.Common
{
    public abstract class TaggedObjectData
    {
        public string Tag { get; set; }
    }

    public interface IObjectRef
    {
        string Tag { get; }
        string TextualId { get; }
        object Model { get; }
    }

    public abstract class TaggedObjectRef<TData> : IObjectRef where TData : TaggedObjectData
    {
        protected TaggedObjectRef(TData data)
        {
            Tag = data.Tag;
            Data = data;
        }

        public string Tag { get; }
        public abstract string TextualId { get; }
        public virtual object Model => null;
        public TData Data;
    }
}