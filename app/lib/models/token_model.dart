// Model metadata refresh token yang diterima daripada API.
// TokenHash tidak dihantar oleh API.
class TokenModel {
  const TokenModel({
    required this.id,
    required this.userId,
    required this.createdAt,
    required this.expiresAt,
    required this.revokedAt,
  });

  final int id;
  final int userId;
  final DateTime createdAt;
  final DateTime expiresAt;
  final DateTime? revokedAt;

  bool get isRevoked => revokedAt != null;

  factory TokenModel.fromJson(Map<String, dynamic> json) {
    final revokedAtValue = json['revokedAt'] as String?;

    return TokenModel(
      id: (json['id'] as num).toInt(),
      userId: (json['userId'] as num).toInt(),
      createdAt: DateTime.parse(json['createdAt'] as String),
      expiresAt: DateTime.parse(json['expiresAt'] as String),
      revokedAt: revokedAtValue == null
          ? null
          : DateTime.tryParse(revokedAtValue),
    );
  }
}
