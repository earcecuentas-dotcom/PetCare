using System;
using System.ComponentModel.DataAnnotations;

namespace PetCare.Models
{
	public class NotFutureDateAttribute : ValidationAttribute
	{
		public override bool IsValid(object value)
		{
			if (value == null) return true; // [Required] manejará nulidad
			if (value is DateTime dt)
			{
				return dt.Date <= DateTime.Now.Date;
			}
			return false;
		}
	}
}
