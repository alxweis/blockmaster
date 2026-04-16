using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

[Serializable]
public class StringStringDictionary : SerializableDictionary<string, string> {}

[Serializable]
public class ObjectColorDictionary : SerializableDictionary<UnityEngine.Object, Color> {}

[Serializable]
public class ColorArrayStorage : SerializableDictionary.Storage<Color[]> {}

[Serializable]
public class StringColorArrayDictionary : SerializableDictionary<string, Color[], ColorArrayStorage> {}

[Serializable]
public class ItemGroupDict : SerializableDictionary<string, int> {
	public ItemGroupDict()
	{
	}

	public ItemGroupDict(SerializableDictionary<string, int> dict) : base(dict)
	{
	}
}

[Serializable]
public class TileDict : SerializableDictionary<Vector2, string> {
	public TileDict()
	{
	}

	public TileDict(SerializableDictionary<Vector2, string> dict) : base(dict)
	{
	}
}

[Serializable]
public class BoolTileDict : SerializableDictionary<Vector2, bool> {
	public BoolTileDict()
	{
	}

	public BoolTileDict(SerializableDictionary<Vector2, bool> dict) : base(dict)
	{
	}
}