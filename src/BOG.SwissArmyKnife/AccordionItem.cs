using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BOG.SwissArmyKnife
{
	/// <summary>
	/// Defines a single item in the accordion.
	/// </summary>
	public class AccordionItem<T> : IJsonOnDeserialized
	{
		void IJsonOnDeserialized.OnDeserialized()
		{
			if (IssueHistory is null)
			{
				throw new JsonException("IssueHistory must not be null.");
			}
		}

		/// <summary>
		/// The unique index value of this item in the accordion.
		/// </summary>
		[JsonRequired]
		[JsonPropertyName("Index")]
		public Int64 Index { get; set; }

		/// <summary>
		/// The time after which the item can be issued for work.
		/// </summary>
		[JsonRequired]
		[JsonPropertyName("AvailableOn")]
		public DateTime AvailableOn { get; set; } = DateTime.MinValue;

		/// <summary>
		/// The times when the item was issued / re-issued for work.
		/// </summary>
		[JsonRequired]
		[JsonPropertyName("IssueHistory")]
		public List<DateTime> IssueHistory { get; set; } = new List<DateTime>();

		/// <summary>
		/// The payload for the object.  No payload is required
		/// </summary>
		[JsonRequired]
		[JsonPropertyName("Payload")]
		[JsonIgnore(Condition = JsonIgnoreCondition.Never)]
		public T Payload { get; set; } = default;
	}
}
