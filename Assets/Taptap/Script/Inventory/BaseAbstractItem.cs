using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{

	public abstract class BaseAbstractItem : ScriptableObject
	{

		[HorizontalGroup("ID")]
		public string ID;
		public bool isTextI2;
		public DictionaryString[] Names = new DictionaryString[1]
		{
			new DictionaryString()
			{
				state = "Default"
			}
		};
		public DictionaryString[] Descriptions = new DictionaryString[1]
		{
			new DictionaryString()
			{
				state = "Default"
			}
		};

		[TableList]
		public DictionarySprite[] Icons = new DictionarySprite[1]
		{
			new DictionarySprite()
			{
				state = "Default"
			}
		};
		[TableList]
		public DictionaryGameObject[] Models = new DictionaryGameObject[1]
		{
			new DictionaryGameObject()
			{
				state = "Default"
			}
		};
		
		[TableList]
		public DictionaryGameObject[] GetMethods = new DictionaryGameObject[1]
		{
			new DictionaryGameObject()
			{
				state = "Default"
			}
		};

		[TableList]
		public DictionaryColor[] Colors = new DictionaryColor[1]
		{
			new DictionaryColor()
			{
				state = "Default"
			}
		};

		public CategoryItem category;

		public virtual Sprite Icon => Icons.Length > 0 ? Icons[0].Value : null;

		public GameObject Model => Models.Length > 0 ? Models[0].Value : null;

		public string Name => Names != null && Names.Length > 0 ? (isTextI2 ? /*Names[0].Value.ToStringI2()*/Names[0].Value : Names[0].Value) : "null";

		public string Description => Descriptions.Length > 0 ? (isTextI2 ? /*Descriptions[0].Value.ToStringI2()*/Descriptions[0].Value : Descriptions[0].Value) : "";
		public Color Color => Colors.Length > 0 ? Colors[0].Value : Color.white;
		public Color TextColor => Colors.Length > 1 ? Colors[1].Value : Color.white;

		public string databaseID;
		public bool ignore = false;
		public Sprite GetIcon(int _index = 0)
		{
			if (_index < 0 && _index >= Icons.Length)
				return null;

			return Icons[_index].Value;
		}

		public string GetDescription(string state = "Default")
		{
			var o = Descriptions.Find(t => t.state == state);
			if (o == null && Descriptions != null && Descriptions.Length > 0)
				o = Descriptions[0];
			return o?.Value;
		}

		public Sprite GetIcon(string state = "Default")
		{
			var o = Icons.Find(t => t.state == state);
			if (o == null && Icons != null && Icons.Length > 0)
				o = Icons[0];
			return o?.Value;
		}
		public GameObject GetModel(string state = "Default")
		{
			DictionaryGameObject o = null;
			foreach (var model in Models)
			{
				if (model.state == state)
				{
					o = model;
					break;
				}
			}
			if (o == null && Models != null && Models.Length > 0)
				o = Models[0];
			return o?.Value;
		}



		public DictionarySprite GetIconDict(string state = "Default")
		{
			var o = Icons.Find(t => t.state == state);
			return o;
		}
	}
	[System.Serializable]
	public abstract class DictionaryObject<T>
	{
		[LabelWidth(100)] public string state;
		[LabelWidth(100)] public T value;
		public virtual T Value
		{
			get => value;
			set => this.value = value;
		}
	}

	[System.Serializable]
	public abstract class DictionaryUnityObject<T> : DictionaryObject<T> where T : Object
	{
		public override T Value
		{
			get
			{
				if (value)
				{
					return base.Value;
				}
				return null;
			}
			set
			{
				base.Value = value;
			}
		}
	}


	[System.Serializable]
	public class DictionarySprite : DictionaryUnityObject<Sprite>
	{

	}


	[System.Serializable]
	public class DictionaryGameObject : DictionaryUnityObject<GameObject>
	{
	}


	[System.Serializable]
	public class DictionaryString : DictionaryObject<string>
	{
	}

	[System.Serializable]
	public class DictionaryColor : DictionaryObject<Color>
	{
	}
}