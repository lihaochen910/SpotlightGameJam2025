namespace SpotlightGameJam2025;

public static class RefValueStorage< T > where T : class {
	
	// 将ID映射到具体的引用类型值
	private static readonly Dictionary< T, int > ValueToID = new ();

	// 将ID映射回引用类型值
	private static T[] IDToValue = new T[ 256 ];

	// 可用的ID栈，用于回收和重用
	private static readonly Stack< int > OpenIDs = new ();

	// 下一个可用的新ID
	private static int nextID = 0;

	/// <summary>
	/// 根据ID获取对应的引用类型值。
	/// </summary>
	/// <param name="id">ID值</param>
	/// <returns>对应的引用类型值</returns>
	public static T GetValue( int id ) {
		if ( id < 0 || id >= nextID ) {
			throw new ArgumentOutOfRangeException( nameof( id ), "Invalid ID." );
		}

		return IDToValue[ id ];
	}

	/// <summary>
	/// 根据引用类型值获取其对应的ID，如果不存在则注册并返回新ID。
	/// </summary>
	/// <param name="value">引用类型值</param>
	/// <returns>对应的ID</returns>
	public static int GetID( T value ) {
		if ( ValueToID.TryGetValue( value, out var id ) ) {
			return id;
		}

		// 如果不存在，则注册新值
		return RegisterValue( value );
	}

	public static bool IsIDValid( int id ) {
		if ( id < 0 || id >= nextID ) {
			return false;
		}

		return true;
	}

	/// <summary>
	/// 注册新的引用类型值并分配ID。
	/// </summary>
	private static int RegisterValue( T value ) {
		int id;

		if ( OpenIDs.Count > 0 ) {
			id = OpenIDs.Pop();
		}
		else {
			if ( nextID >= IDToValue.Length ) {
				// 如果容量不足，则双倍扩容
				Array.Resize( ref IDToValue, IDToValue.Length * 2 );
			}

			id = nextID++;
		}

		ValueToID[ value ] = id;
		IDToValue[ id ] = value;
		return id;
	}

	/// <summary>
	/// 移除一个ID，使其可以被重用。
	/// 注意：这个方法需要外部机制来判断何时可以安全地移除。
	/// </summary>
	public static void RemoveID( int id ) {
		if ( id < 0 || id >= nextID ) return;

		T value = IDToValue[ id ];
		if ( value == null ) return;

		IDToValue[ id ] = null;
		ValueToID.Remove( value );
		OpenIDs.Push( id );
	}

}
