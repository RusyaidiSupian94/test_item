import 'package:material_ui/material_ui.dart';

import '../core/auth/auth_state.dart';
import '../core/services/api_service.dart';
import '../models/user_model.dart';

// DashboardPage ialah ringkasan selepas login.
// Table penuh dipisahkan ke UsersPage dan TokensPage.
class DashboardPage extends StatefulWidget {
  const DashboardPage({super.key, required this.auth});

  final AuthState auth;

  @override
  State<DashboardPage> createState() => _DashboardPageState();
}

class _DashboardPageState extends State<DashboardPage> {
  UserModel? _currentUser;
  bool _isLoading = true;
  String? _errorMessage;

  @override
  void initState() {
    super.initState();
    _loadCurrentUser();
  }

  // GET /api/auth/me mendapatkan user berdasarkan claim dalam JWT.
  Future<void> _loadCurrentUser() async {
    try {
      final user = await widget.auth.api.getMe();
      if (!mounted) return;
      setState(() {
        _currentUser = user;
        _isLoading = false;
      });
    } on ApiException catch (error) {
      if (!mounted) return;
      setState(() {
        _errorMessage = error.message;
        _isLoading = false;
      });
    }
  }

  @override
  Widget build(BuildContext context) {
    if (_isLoading) {
      return const Center(child: CircularProgressIndicator());
    }

    if (_errorMessage != null) {
      return Center(child: Text(_errorMessage!));
    }

    return ListView(
      padding: const EdgeInsets.all(24),
      children: [
        Text(
          'Dashboard',
          style: Theme.of(context).textTheme.headlineSmall,
        ),
        const SizedBox(height: 8),
        Text('Selamat datang, ${_currentUser?.name ?? ''}!'),
        Text(_currentUser?.email ?? ''),
        const SizedBox(height: 24),
        Wrap(
          spacing: 16,
          runSpacing: 16,
          children: [
            _InfoCard(
              icon: Icons.people_outline,
              title: 'Users',
              subtitle: 'Lihat data user SQLite',
            ),
            _InfoCard(
              icon: Icons.key_outlined,
              title: 'Tokens',
              subtitle: 'Lihat metadata refresh token',
            ),
          ],
        ),
        const SizedBox(height: 24),
      ],
    );
  }
}

class _InfoCard extends StatelessWidget {
  const _InfoCard({
    required this.icon,
    required this.title,
    required this.subtitle,
  });

  final IconData icon;
  final String title;
  final String subtitle;

  @override
  Widget build(BuildContext context) {
    return SizedBox(
      width: 260,
      child: Card(
        child: Padding(
          padding: const EdgeInsets.all(20),
          child: Row(
            children: [
              Icon(icon, size: 34),
              const SizedBox(width: 16),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      title,
                      style: Theme.of(context).textTheme.titleMedium,
                    ),
                    Text(subtitle),
                  ],
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
