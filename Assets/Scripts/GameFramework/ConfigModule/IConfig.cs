namespace GameFramework.Config
{
	/// <summary>
	/// 每个Config的基类
	/// </summary>
	public interface IConfig
	{
		int ID { get; }
	}

    public interface IKVConfig : IConfig
    {
		string Name { get; }
        string DataType { get; }
		string Value { get; }
    }
}