// Data profile yang diterima daripada /api/profile.
class ProfileModel {
  const ProfileModel({
    required this.id,
    required this.name,
    required this.email,
    required this.createdAt,
    required this.dateOfBirth,
    required this.address1,
    required this.address2,
    required this.address3,
    required this.postcode,
    required this.city,
    required this.state,
    required this.country,
  });

  final int id;
  final String name;
  final String email;
  final DateTime createdAt;
  final DateTime? dateOfBirth;
  final String? address1;
  final String? address2;
  final String? address3;
  final String? postcode;
  final String? city;
  final String? state;
  final String? country;

  factory ProfileModel.fromJson(Map<String, dynamic> json) {
    return ProfileModel(
      id: (json['id'] as num).toInt(),
      name: json['name'] as String,
      email: json['email'] as String,
      createdAt: DateTime.parse(json['createdAt'] as String),
      dateOfBirth: _parseDate(json['dateOfBirth'] as String?),
      address1: json['address1'] as String?,
      address2: json['address2'] as String?,
      address3: json['address3'] as String?,
      postcode: json['postcode'] as String?,
      city: json['city'] as String?,
      state: json['state'] as String?,
      country: json['country'] as String?,
    );
  }

  static DateTime? _parseDate(String? value) {
    return value == null ? null : DateTime.tryParse(value);
  }
}
