using Godot;
using System.Collections.Generic;

public enum WeaponType
{
	Pistol,
	Shotgun,
	SMG,
	Rifle,
	Sniper,
	CompositeBow,
	Turret,
	Knife
}

public class WeaponData
{
	public WeaponType Type { get; set; }
	public string Name { get; set; }
	public int Damage { get; set; }
	public float FireRate { get; set; }
	public int MaxAmmo { get; set; }
	public int MagazineSize { get; set; }
	public float ReloadTime { get; set; }
	public float BulletSpeed { get; set; }
	public int BulletCount { get; set; }
	public float SpreadAngle { get; set; }
	public bool Piercing { get; set; }
	public Color BulletColor { get; set; }
	public float BulletSize { get; set; }
	public float Knockback { get; set; }
	public bool IsArrow { get; set; }
	public bool IsPlaceable { get; set; }
	public bool IsMelee { get; set; }
	public float MeleeRange { get; set; }

	public WeaponData Clone()
	{
		return new WeaponData
		{
			Type = Type,
			Name = Name,
			Damage = Damage,
			FireRate = FireRate,
			MaxAmmo = MaxAmmo,
			MagazineSize = MagazineSize,
			ReloadTime = ReloadTime,
			BulletSpeed = BulletSpeed,
			BulletCount = BulletCount,
			SpreadAngle = SpreadAngle,
			Piercing = Piercing,
			BulletColor = BulletColor,
			BulletSize = BulletSize,
			Knockback = Knockback,
			IsArrow = IsArrow,
			IsPlaceable = IsPlaceable,
			IsMelee = IsMelee,
			MeleeRange = MeleeRange
		};
	}
}

public static class WeaponDatabase
{
	public static WeaponData GetWeapon(WeaponType type)
	{
		return type switch
		{
			WeaponType.Pistol => new WeaponData
			{
				Type = WeaponType.Pistol,
				Name = "手枪",
				Damage = 12,
				FireRate = 0.3f,
				MaxAmmo = -1,
				MagazineSize = 12,
				ReloadTime = 1.0f,
				BulletSpeed = 900f,
				BulletCount = 1,
				SpreadAngle = 0f,
				Piercing = false,
				BulletColor = new Color(1f, 0.9f, 0.3f),
				BulletSize = 4f,
				Knockback = 50f
			},
			WeaponType.Shotgun => new WeaponData
			{
				Type = WeaponType.Shotgun,
				Name = "霰弹枪",
				Damage = 8,
				FireRate = 0.8f,
				MaxAmmo = 30,
				MagazineSize = 6,
				ReloadTime = 1.8f,
				BulletSpeed = 700f,
				BulletCount = 5,
				SpreadAngle = 25f,
				Piercing = false,
				BulletColor = new Color(1f, 0.6f, 0.2f),
				BulletSize = 3f,
				Knockback = 120f
			},
			WeaponType.SMG => new WeaponData
			{
				Type = WeaponType.SMG,
				Name = "冲锋枪",
				Damage = 7,
				FireRate = 0.07f,
				MaxAmmo = 150,
				MagazineSize = 30,
				ReloadTime = 1.5f,
				BulletSpeed = 800f,
				BulletCount = 1,
				SpreadAngle = 8f,
				Piercing = false,
				BulletColor = new Color(1f, 1f, 0.5f),
				BulletSize = 3f,
				Knockback = 20f
			},
			WeaponType.Rifle => new WeaponData
			{
				Type = WeaponType.Rifle,
				Name = "步枪",
				Damage = 22,
				FireRate = 0.15f,
				MaxAmmo = 90,
				MagazineSize = 20,
				ReloadTime = 1.3f,
				BulletSpeed = 1100f,
				BulletCount = 1,
				SpreadAngle = 3f,
				Piercing = false,
				BulletColor = new Color(0.5f, 0.8f, 1f),
				BulletSize = 4f,
				Knockback = 60f
			},
			WeaponType.Sniper => new WeaponData
			{
				Type = WeaponType.Sniper,
				Name = "狙击枪",
				Damage = 80,
				FireRate = 1.2f,
				MaxAmmo = 15,
				MagazineSize = 5,
				ReloadTime = 2.2f,
				BulletSpeed = 1800f,
				BulletCount = 1,
				SpreadAngle = 0f,
				Piercing = true,
				BulletColor = new Color(0.8f, 0.3f, 1f),
				BulletSize = 5f,
				Knockback = 200f
			},
			WeaponType.CompositeBow => new WeaponData
			{
				Type = WeaponType.CompositeBow,
				Name = "复合弓",
				Damage = 10,
				FireRate = 0.15f,
				MaxAmmo = 80,
				MagazineSize = 1,
				ReloadTime = 0.8f,
				BulletSpeed = 800f,
				BulletCount = 1,
				SpreadAngle = 0f,
				Piercing = false,
				BulletColor = new Color(0.4f, 1f, 0.6f),
				BulletSize = 5f,
				Knockback = 180f,
				IsArrow = true
			},
			WeaponType.Turret => new WeaponData
			{
				Type = WeaponType.Turret,
				Name = "炮台",
				Damage = 10,
				FireRate = 0.5f,
				MaxAmmo = -1,
				MagazineSize = 1,
				ReloadTime = 0.1f,
				BulletSpeed = 600f,
				BulletCount = 1,
				SpreadAngle = 0f,
				Piercing = false,
				BulletColor = new Color(1f, 0.5f, 0.2f),
				BulletSize = 3f,
				Knockback = 30f,
				IsPlaceable = true
			},
			WeaponType.Knife => new WeaponData
			{
				Type = WeaponType.Knife,
				Name = "小刀",
				Damage = 15,
				FireRate = 0.35f,
				MaxAmmo = -1,
				MagazineSize = -1,
				ReloadTime = 0f,
				BulletSpeed = 0f,
				BulletCount = 1,
				SpreadAngle = 0f,
				Piercing = false,
				BulletColor = new Color(0.8f, 0.8f, 0.9f),
				BulletSize = 3f,
				Knockback = 80f,
				IsMelee = true,
				MeleeRange = 80f
			},
			_ => GetWeapon(WeaponType.Pistol)
		};
	}

	public static List<WeaponType> GetAllTypes()
	{
		return new List<WeaponType>
		{
			WeaponType.Pistol,
			WeaponType.Shotgun,
			WeaponType.SMG,
			WeaponType.Rifle,
			WeaponType.Sniper,
			WeaponType.CompositeBow,
			WeaponType.Turret,
			WeaponType.Knife
		};
	}
}
