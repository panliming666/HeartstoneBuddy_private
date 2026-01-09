using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.ServiceModel;
using System.Text;
using System.Threading;
using Buddy.Auth;
using Buddy.Auth.Objects;
using Buddy.Auth.SR;
using ns6;

namespace ns8
{
	internal class Class40
	{
		[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Delegate)]
		private sealed class Attribute0 : Attribute
		{
		}

		public static string string_0;

		[CompilerGenerated]
		private static string string_1;

		private static EndpointAddress endpointAddress_0;

		[CompilerGenerated]
		private static EventHandler eventHandler_0;

		[CompilerGenerated]
		private static EventHandler eventHandler_1;

		[CompilerGenerated]
		private static EventHandler eventHandler_2;

		[CompilerGenerated]
		private static string string_2;

		[CompilerGenerated]
		private static Region region_0;

		internal readonly AClient aclient_0;

		private static byte[] byte_0;

		private static Stopwatch stopwatch_0;

		private const string string_3 = "<RSAKeyValue><Modulus>t0aG8IaxqGaPj0mJN8HwD0BDm57mUdEnuiq+ANRH5A+rLoLrHbCfgDaslUckBzzlUqXHncDGARD8tYbVRjFWjbH4oWPLvKfjx/ZmIIvzVxOj5Uo9r95qJdS+DNh7oVP8pFavEtSOurXYrw0uRbj08r1zrrIsrssfXVBw2PI/pCy+gX3WeydXQknczl97bKIOBAFobMpLUBsQcM8Bs8gJC+f81cGw1ndhAwqZYRpR/KlDdEw0vWACpOMBIdeLAK0akx2deWvquAGRmLJBaJInOGpYRa6kVqcXRIG1vB2Zh3x9GhYeoeAQMVcogTvIxgNfiGNNc6CgsyRWoikLYS+1UQ==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";

		public static string String_0
		{
			[CompilerGenerated]
			get
			{
				return string_1;
			}
			[CompilerGenerated]
			private set
			{
				string_1 = value;
			}
		}

		public static string String_1
		{
			[CompilerGenerated]
			get
			{
				return string_2;
			}
			[CompilerGenerated]
			private set
			{
				string_2 = value;
			}
		}

		public static Region Region_0
		{
			[CompilerGenerated]
			get
			{
				return region_0;
			}
			[CompilerGenerated]
			private set
			{
				region_0 = value;
			}
		}

		public string String_2
		{
			get
			{
				return string_0;
			}
			set
			{
				string_0 = value;
			}
		}

		public CommunicationState CommunicationState_0 => aclient_0.State;

		public static event EventHandler Event_0
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = eventHandler_0;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
				}
				while ((object)eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = eventHandler_0;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
				}
				while ((object)eventHandler != eventHandler2);
			}
		}

		public static event EventHandler Event_1
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = eventHandler_1;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
				}
				while ((object)eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = eventHandler_1;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
				}
				while ((object)eventHandler != eventHandler2);
			}
		}

		public static event EventHandler Event_2
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = eventHandler_2;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange(ref eventHandler_2, value2, eventHandler2);
				}
				while ((object)eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = eventHandler_2;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange(ref eventHandler_2, value2, eventHandler2);
				}
				while ((object)eventHandler != eventHandler2);
			}
		}

		static Class40()
		{
			SetAuthAddress(Region.BestLatency);
		}
		/// <summary>
		/// 通过区域性信息 设置授权访问的地址
		/// </summary>
		/// <param name="region_1"></param>
		public static void SetAuthAddress(Region region_1)
		{
			Region_0 = region_1;
			string arg;
			if (region_1 == Region.BestLatency)
			{
				String_1 = null;
				arg = "auth.buddyauth.com";
			}
			else
			{
				String_1 = smethod_1(region_1);
				arg = $"auth.{String_1}.buddyauth.com";
			}
			endpointAddress_0 = new EndpointAddress($"net.tcp://{arg}:5031/AuthService.svc");
		}

		private static string smethod_1(Region region_1)
		{
			return region_1 switch
			{
				Region.Europe => "eu", 
				Region.NorthAmerica => "na", 
				Region.China => "cn", 
				Region.SoutheastAsia => "sea", 
				_ => throw new ArgumentOutOfRangeException("region"), 
			};
		}

		private static Region smethod_2(string string_4)
		{
			return string_4.ToLowerInvariant() switch
			{
				"sea" => Region.SoutheastAsia, 
				"cn" => Region.China, 
				"na" => Region.NorthAmerica, 
				"eu" => Region.Europe, 
				_ => throw new ArgumentOutOfRangeException("regionAbbrev"), 
			};
		}

		public static void smethod_3()
		{
			eventHandler_2?.Invoke(null, null);
		}

		public Class40()
		{
			NetTcpBinding binding = new NetTcpBinding(SecurityMode.None)
			{
				PortSharingEnabled = true,
				MaxReceivedMessageSize = 2147483647L,
				ReaderQuotas = 
				{
					MaxArrayLength = int.MaxValue
				},
				SendTimeout = new TimeSpan(0, 10, 0)
			};
			aclient_0 = new AClient(binding, endpointAddress_0);
		}

		[Obsolete("Does nothing")]
		public void method_0()
		{
		}

		public void method_1()
		{
			aclient_0.Abort();
		}

		public void method_2()
		{
			aclient_0.Close();
		}
		/// <summary>
		/// 通过AClient发送net.tcp
		/// </summary>
		/// <param name="enum4_0"></param>
		/// <param name="object_0"></param>
		/// <returns></returns>
		private d0 AClientDo(Enum4 enum4_0, params object[] object_0)
		{
			return aclient_0.Do((byte)enum4_0, object_0);
		}

		private bool method_4()
		{
			return !string.IsNullOrEmpty(String_2);
		}
		/// <summary>
		/// 授权登录
		/// </summary>
		/// <param name="authKey"></param>
		/// <param name="byte_1"></param>
		/// <param name="long_0"></param>
		/// <returns></returns>
		public d0 AuthLogin(string authKey, byte byte_1, long long_0)
		{
			string text = Class41.smethod_2("AUTH_KEY");
			d0 d = AClientDo(Enum4.Login, authKey, text, byte_1, long_0);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			if (d.Success)
			{
				String_2 = Encoding.ASCII.GetString(d.Data);
				SetAuthAddress(smethod_2(d.Info));
			}
			return d;
		}

		public r0 method_6()
		{
			if (!method_4())
			{
				return new r0
				{
					Success = false,
					Body = "Invalid Session"
				};
			}
			d0 d = AClientDo(Enum4.Logout, String_2);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			return d;
		}

		public d0 method_7(string string_4, string string_5, bool bool_0 = false)
		{
			if (!method_4())
			{
				return new d0
				{
					Success = false,
					Body = "Invalid Session"
				};
			}
			d0 d = AClientDo(Enum4.Offsets, String_2, string_4, string_5, bool_0);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			if (d.Data != null && d.Data.Length != 0)
			{
				byte[] bytes = Encoding.ASCII.GetBytes(String_2);
				byte[] bytes2 = Encoding.ASCII.GetBytes(String_2);
				Array.Reverse(bytes2);
				d.Data = Class41.smethod_5(d.Data, bytes, bytes2);
			}
			String_0 = d.Info;
			return d;
		}

		private void method_8()
		{
			Process.GetCurrentProcess().Kill();
		}

		private ulong method_9()
		{
			ulong num = 14695981039346656037uL;
			uint id = (uint)Process.GetCurrentProcess().Id;
			byte[] array = new byte[4]
			{
				(byte)id,
				(byte)(id >> 8),
				(byte)(id >> 16),
				(byte)(id >> 24)
			};
			foreach (byte b in array)
			{
				num *= 1099511628211L;
				num ^= b;
			}
			string location = Assembly.GetEntryAssembly().Location;
			foreach (char c in location)
			{
				num ^= (byte)c;
				num *= 1099511628211L;
			}
			return num;
		}

		public unsafe r0 method_10(params object[] object_0)
		{
			if (method_4() && (stopwatch_0 == null || stopwatch_0.Elapsed.TotalMinutes <= 5.0))
			{
				long timestamp = Stopwatch.GetTimestamp();
				ulong num = method_9();
				long num2 = 0L;
				if (byte_0 != null)
				{
					if (byte_0.Length != 272)
					{
						method_8();
					}
					ulong num3;
					fixed (byte* ptr = byte_0)
					{
						num2 = *(long*)(ptr + 0);
						num3 = *(ulong*)(ptr + 8);
					}
					if ((timestamp - num2) / Stopwatch.Frequency > 720L)
					{
						method_8();
					}
					if (num != num3)
					{
						method_8();
					}
					byte[] rgbHash;
					using (SHA256Managed sHA256Managed = new SHA256Managed())
					{
						rgbHash = sHA256Managed.ComputeHash(byte_0, 0, 16);
					}
					using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
					rSACryptoServiceProvider.PersistKeyInCsp = false;
					rSACryptoServiceProvider.FromXmlString("<RSAKeyValue><Modulus>t0aG8IaxqGaPj0mJN8HwD0BDm57mUdEnuiq+ANRH5A+rLoLrHbCfgDaslUckBzzlUqXHncDGARD8tYbVRjFWjbH4oWPLvKfjx/ZmIIvzVxOj5Uo9r95qJdS+DNh7oVP8pFavEtSOurXYrw0uRbj08r1zrrIsrssfXVBw2PI/pCy+gX3WeydXQknczl97bKIOBAFobMpLUBsQcM8Bs8gJC+f81cGw1ndhAwqZYRpR/KlDdEw0vWACpOMBIdeLAK0akx2deWvquAGRmLJBaJInOGpYRa6kVqcXRIG1vB2Zh3x9GhYeoeAQMVcogTvIxgNfiGNNc6CgsyRWoikLYS+1UQ==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>");
					RSAPKCS1SignatureDeformatter rSAPKCS1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rSACryptoServiceProvider);
					rSAPKCS1SignatureDeformatter.SetHashAlgorithm("SHA256");
					byte[] array = new byte[byte_0.Length - 16];
					for (int i = 0; i < byte_0.Length - 16; i++)
					{
						array[i] = byte_0[16 + i];
					}
					if (!rSAPKCS1SignatureDeformatter.VerifySignature(rgbHash, array))
					{
						method_8();
					}
				}
				byte[] array2 = null;
				if (num2 == 0L || (timestamp - num2) / Stopwatch.Frequency > 540L)
				{
					array2 = new byte[16];
					fixed (byte* ptr2 = array2)
					{
						*(long*)(ptr2 + 0) = timestamp;
						*(ulong*)(ptr2 + 8) = num;
					}
				}
				List<object> list = object_0.ToList();
				list.Insert(0, String_2);
				if (array2 != null)
				{
					list.Insert(1, array2);
				}
				d0 d;
				using (new Class47(aclient_0, TimeSpan.FromSeconds(30.0)))
				{
					d = AClientDo(Enum4.Heartbeat, list.ToArray());
				}
				if (array2 != null && d.Data != null && d.Data.Length == 272)
				{
					byte_0 = d.Data;
				}
				if (d.Success || stopwatch_0 == null)
				{
					stopwatch_0 = Stopwatch.StartNew();
				}
				if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
				{
					eventHandler_1?.Invoke(null, null);
				}
				eventHandler_0?.Invoke(null, null);
				return d;
			}
			stopwatch_0 = null;
			return new r0
			{
				Success = false,
				Body = "Invalid Session"
			};
		}

		public d0 method_11(string string_4, byte byte_1 = 2)
		{
			if (!method_4())
			{
				return new d0
				{
					Success = false,
					Body = "Invalid Session"
				};
			}
			d0 d = AClientDo(Enum4.Mesh, String_2, string_4, byte_1);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			return d;
		}

		public d0 method_12(string string_4, string string_5, byte byte_1 = 2)
		{
			if (!method_4())
			{
				return new d0
				{
					Success = false,
					Body = "Invalid Session"
				};
			}
			d0 d = AClientDo(Enum4.HB_MESH_FROM_MAP, String_2, string_4, string_5, byte_1);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			return d;
		}

		public d0 method_13(WoWNpc[] woWNpc_0)
		{
			if (!method_4())
			{
				return new d0
				{
					Success = false,
					Body = "Invalid Session"
				};
			}
			d0 d = AClientDo(Enum4.HBInsertNpc, String_2, woWNpc_0, Assembly.GetEntryAssembly().GetName().Version.Build);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			return d;
		}

		public d0 method_14(WoWMailboxEx[] woWMailboxEx_0)
		{
			if (!method_4())
			{
				return new d0
				{
					Success = false,
					Body = "Invalid Session"
				};
			}
			d0 d = AClientDo(Enum4.HBInsertMailbox, String_2, woWMailboxEx_0, Assembly.GetEntryAssembly().GetName().Version.Build);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			return d;
		}

		public d0 method_15(WoWFragment woWFragment_0)
		{
			if (!method_4())
			{
				return new d0
				{
					Success = false,
					Body = "Invalid Session"
				};
			}
			d0 d = AClientDo(Enum4.HBInsertFragment, String_2, woWFragment_0, Assembly.GetEntryAssembly().GetName().Version.Build);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			return d;
		}

		public d0 method_16(string string_4, byte byte_1 = 2)
		{
			if (!method_4())
			{
				return new d0
				{
					Success = false,
					Body = "Invalid Session"
				};
			}
			string_4 += ((byte_1 == 2) ? "_v2" : "");
			d0 d = AClientDo(Enum4.Tilemap, String_2, string_4, byte_1);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			return d;
		}

		public d0 method_17(string string_4, byte byte_1 = 2)
		{
			if (!method_4())
			{
				return new d0
				{
					Success = false,
					Body = "Invalid Session"
				};
			}
			d0 d = AClientDo(Enum4.HB_MAPMETADATA, String_2, string_4, byte_1);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			return d;
		}

		public d0 method_18(string string_4, byte[] byte_1, byte byte_2 = 2)
		{
			if (!method_4())
			{
				return new d0
				{
					Success = false,
					Body = "Invalid Session"
				};
			}
			d0 d = AClientDo(Enum4.HB_GAMEOBJ_MESH_QUERY, String_2, string_4, byte_1, byte_2);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			return d;
		}

		public r0 method_19(UsageInfo usageInfo_0)
		{
			if (!method_4())
			{
				return new d0
				{
					Success = false,
					Body = "Invalid Session"
				};
			}
			r0 r = AClientDo(Enum4.UsageInfo, String_2, usageInfo_0);
			if (!string.IsNullOrEmpty(r.Body) && r.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			return r;
		}

		public Dictionary<string, string> method_20(byte byte_1)
		{
			Dictionary<string, string> result = new Dictionary<string, string>();
			if (!method_4())
			{
				return result;
			}
			d0 d = AClientDo(Enum4.StoreGetProductList, String_2, byte_1);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			if (d.Success && d.Data != null && d.Data.Length != 0)
			{
				DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(Dictionary<string, string>));
				using MemoryStream stream = new MemoryStream(d.Data);
				return (Dictionary<string, string>)dataContractSerializer.ReadObject(stream);
			}
			return result;
		}

		public List<StoreProduct> method_21(byte byte_1, string[] string_4)
		{
			List<StoreProduct> result = new List<StoreProduct>();
			if (!method_4())
			{
				return result;
			}
			d0 d = AClientDo(Enum4.StoreGetProducts, String_2, byte_1, string_4);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			if (d.Success && d.Data != null && d.Data.Length != 0)
			{
				DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(List<StoreProduct>));
				using MemoryStream stream = new MemoryStream(d.Data);
				return (List<StoreProduct>)dataContractSerializer.ReadObject(stream);
			}
			return result;
		}

		public r0 method_22(string string_4, string string_5, string string_6, int int_0)
		{
			if (!method_4())
			{
				return new r0
				{
					Success = false,
					Body = "Invalid Session"
				};
			}
			d0 d = AClientDo(Enum4.BGJoined, String_2, string_4, string_5, string_6, int_0);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			return d;
		}

		public r0 method_23(string string_4, string string_5)
		{
			if (!method_4())
			{
				return new r0
				{
					Success = false,
					Body = "Invalid Session"
				};
			}
			d0 d = AClientDo(Enum4.BGLeaderChanged, String_2, string_4, string_5);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			return d;
		}

		public r0 method_24(string string_4)
		{
			if (!method_4())
			{
				return new r0
				{
					Success = false,
					Body = "Invalid Session"
				};
			}
			d0 d = AClientDo(Enum4.BGFinished, String_2, string_4);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			return d;
		}

		public d0 method_25(string string_4)
		{
			if (!method_4())
			{
				return new d0
				{
					Success = false,
					Body = "Invalid Session",
					Data = null
				};
			}
			d0 d = AClientDo(Enum4.AB_GetScript, String_2, string_4);
			if (!string.IsNullOrEmpty(d.Body) && d.Body == "TRIPWIRE")
			{
				eventHandler_1?.Invoke(null, null);
			}
			return d;
		}
	}
}
