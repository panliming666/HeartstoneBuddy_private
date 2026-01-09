using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Triton.Common.Math
{
	public struct Vector2 : IEquatable<Vector2>
	{
		public float X;

		public float Y;

		[CompilerGenerated]
		private static Vector2 vector2_0;

		[CompilerGenerated]
		private static Vector2 vector2_1;

		public static Vector2 Zero
		{
			[CompilerGenerated]
			get
			{
				return vector2_0;
			}
			[CompilerGenerated]
			private set
			{
				vector2_0 = value;
			}
		}

		public static Vector2 One
		{
			[CompilerGenerated]
			get
			{
				return vector2_1;
			}
			[CompilerGenerated]
			private set
			{
				vector2_1 = value;
			}
		}

		static Vector2()
		{
			Zero = new Vector2(0f, 0f);
			One = new Vector2(1f, 1f);
		}

		public Vector2(float x, float y)
		{
			X = x;
			Y = y;
		}

		public float Length()
		{
			return (float)System.Math.Sqrt(LengthSqr());
		}

		public float LengthSqr()
		{
			return X * X + Y * Y;
		}

		public void Normalize()
		{
			float divisor = Length();
			Divide(ref this, divisor, out this);
		}

		public float Distance(Vector2 v)
		{
			return Distance(ref this, ref v);
		}

		public float Distance(ref Vector2 v)
		{
			return Distance(ref this, ref v);
		}

		public float DistanceSqr(Vector2 v)
		{
			return DistanceSqr(ref this, ref v);
		}

		public float DistanceSqr(ref Vector2 v)
		{
			return DistanceSqr(ref this, ref v);
		}

		public Vector2i ToVector2i()
		{
			return new Vector2i((int)X, (int)Y);
		}

		public Vector3 ToVector3()
		{
			return new Vector3(X, Y, 0f);
		}

		public bool Equals(Vector2 other)
		{
			return Equals(ref this, ref other);
		}

		public bool Equals(ref Vector2 other)
		{
			return Equals(ref this, ref other);
		}

		public static bool Equals(ref Vector2 v1, ref Vector2 v2)
		{
			if (v1.X == v2.X)
			{
				return v1.Y == v2.Y;
			}
			return false;
		}

		public static bool operator ==(Vector2 ls, Vector2 rs)
		{
			return Equals(ref ls, ref rs);
		}

		public static bool operator !=(Vector2 ls, Vector2 rs)
		{
			return !Equals(ref ls, ref rs);
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			try
			{
				return Equals((Vector2)obj);
			}
			catch (InvalidCastException)
			{
				return false;
			}
		}

		public override int GetHashCode()
		{
			return (X.GetHashCode() * 397) ^ Y.GetHashCode();
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{{{0}, {1}}}", X, Y);
		}

		public static Vector2 operator +(Vector2 ls, Vector2 rs)
		{
			Add(ref ls, ref rs, out var result);
			return result;
		}

		public static Vector2 operator -(Vector2 ls, Vector2 rs)
		{
			Subtract(ref ls, ref rs, out var result);
			return result;
		}

		public static Vector2 operator -(Vector2 v)
		{
			v.X = 0f - v.X;
			v.Y = 0f - v.Y;
			return v;
		}

		public static Vector2 operator *(Vector2 ls, Vector2 rs)
		{
			Multiply(ref ls, ref rs, out var result);
			return result;
		}

		public static Vector2 operator *(Vector2 ls, float rs)
		{
			Multiply(ref ls, rs, out var result);
			return result;
		}

		public static Vector2 operator /(Vector2 ls, Vector2 rs)
		{
			Multiply(ref ls, ref rs, out var result);
			return result;
		}

		public static Vector2 operator /(Vector2 ls, float rs)
		{
			Divide(ref ls, rs, out var result);
			return result;
		}

		public static void Add(ref Vector2 v1, ref Vector2 v2, out Vector2 result)
		{
			result.X = v1.X + v2.X;
			result.Y = v1.Y + v2.Y;
		}

		public static void Subtract(ref Vector2 v1, ref Vector2 v2, out Vector2 result)
		{
			result.X = v1.X - v2.X;
			result.Y = v1.Y - v2.Y;
		}

		public static void Multiply(ref Vector2 v1, ref Vector2 v2, out Vector2 result)
		{
			result.X = v1.X * v2.X;
			result.Y = v1.Y * v2.Y;
		}

		public static void Multiply(ref Vector2 v1, float scalar, out Vector2 result)
		{
			result.X = v1.X * scalar;
			result.Y = v1.Y * scalar;
		}

		public static void Divide(ref Vector2 v1, ref Vector2 v2, out Vector2 result)
		{
			result.X = v1.X / v2.X;
			result.Y = v1.Y / v2.Y;
		}

		public static void Divide(ref Vector2 v1, float divisor, out Vector2 result)
		{
			float scalar = 1f / divisor;
			Multiply(ref v1, scalar, out result);
		}

		public static float Distance(ref Vector2 v1, ref Vector2 v2)
		{
			return (float)System.Math.Sqrt(DistanceSqr(ref v1, ref v2));
		}

		public static float DistanceSqr(ref Vector2 v1, ref Vector2 v2)
		{
			float num = v1.X - v2.X;
			float num2 = v1.Y - v2.Y;
			return num * num + num2 * num2;
		}

		public static void GetDirection(ref Vector2 from, ref Vector2 to, out Vector2 dir)
		{
			Subtract(ref to, ref from, out dir);
			dir.Normalize();
		}

		public static Vector2 Min(Vector2 v1, Vector2 v2)
		{
			Min(ref v1, ref v2, out var result);
			return result;
		}

		public static void Min(ref Vector2 v1, ref Vector2 v2, out Vector2 result)
		{
			result.X = System.Math.Min(v1.X, v2.X);
			result.Y = System.Math.Min(v1.Y, v2.Y);
		}

		public static Vector2 Max(Vector2 v1, Vector2 v2)
		{
			Max(ref v1, ref v2, out var result);
			return result;
		}

		public static void Max(ref Vector2 v1, ref Vector2 v2, out Vector2 result)
		{
			result.X = System.Math.Max(v1.X, v2.X);
			result.Y = System.Math.Max(v1.Y, v2.Y);
		}

		public static float Dot(Vector2 v1, Vector2 v2)
		{
			return v1.X * v2.X + v1.Y * v2.Y;
		}
	}
}
