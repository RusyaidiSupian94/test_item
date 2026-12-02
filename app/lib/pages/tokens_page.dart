import 'package:material_ui/material_ui.dart';

import '../core/services/api_service.dart';
import '../models/token_model.dart';

// Page ini menunjukkan metadata RefreshTokens daripada SQLite melalui /api/tokens.
class TokensPage extends StatefulWidget {
  const TokensPage({super.key, required this.api});

  final ApiService api;

  @override
  State<TokensPage> createState() => _TokensPageState();
}

class _TokensPageState extends State<TokensPage> {
  List<TokenModel> _tokens = const [];
  bool _isLoading = true;
  String? _errorMessage;

  @override
  void initState() {
    super.initState();
    _loadTokens();
  }

  Future<void> _loadTokens() async {
    setState(() {
      _isLoading = true;
      _errorMessage = null;
    });

    try {
      final tokens = await widget.api.getTokens();
      if (!mounted) return;
      setState(() {
        _tokens = tokens;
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

  String _formatDate(DateTime value) {
    final local = value.toLocal();
    return '${local.day}/${local.month}/${local.year} '
        '${local.hour.toString().padLeft(2, '0')}:${local.minute.toString().padLeft(2, '0')}';
  }

  //String _status(TokenModel token) {
  //  if (token.isRevoked) return 'Revoked';
  //  if (token.expiresAt.isBefore(DateTime.now())) return 'Expired';
  //  return 'Active';
  //}

  //Color _statusColor(BuildContext context, TokenModel token) {
  //  if (_status(token) == 'Active') {
  //    return Colors.green;
  //  }
  //  return Theme.of(context).colorScheme.error;
  //}

  @override
  Widget build(BuildContext context) {
    if (_isLoading) {
      return const Center(child: CircularProgressIndicator());
    }

    if (_errorMessage != null) {
      return Center(child: Text(_errorMessage!));
    }

    return RefreshIndicator(
      onRefresh: _loadTokens,
      child: ListView(
        physics: const AlwaysScrollableScrollPhysics(),
        padding: const EdgeInsets.all(24),
        children: [
          Text(
            'Refresh tokens',
            style: Theme.of(context).textTheme.headlineSmall,
          ),
          const SizedBox(height: 8),
          const Text(
            'TokenHash tidak dipaparkan. Hanya metadata token ditunjukkan.',
          ),
          const SizedBox(height: 16),
          if (_tokens.isEmpty)
            const Card(
              child: Padding(
                padding: EdgeInsets.all(20),
                child: Text('Belum ada refresh token.'),
              ),
            )
          else
            Card(
              clipBehavior: Clip.antiAlias,
              child: SingleChildScrollView(
                scrollDirection: Axis.horizontal,
                child: DataTable(
                  columns: const [
                    DataColumn(label: Text('ID')),
                    DataColumn(label: Text('User ID')),
                    DataColumn(label: Text('Dicipta')),
                    DataColumn(label: Text('Tamat')),
                    //DataColumn(label: Text('Status')),
                  ],
                  rows: _tokens
                      .map(
                        (token) => DataRow(
                          cells: [
                            DataCell(Text(token.id.toString())),
                            DataCell(Text(token.userId.toString())),
                            DataCell(Text(_formatDate(token.createdAt))),
                            DataCell(Text(_formatDate(token.expiresAt))),
                            //DataCell(
                            //  Text(
                            //    _status(token),
                            //    style: TextStyle(
                            //      color: _statusColor(context, token),
                            //      fontWeight: FontWeight.bold,
                            //    ),
                            //  ),
                            //),
                          ],
                        ),
                      )
                      .toList(),
                ),
              ),
            ),
        ],
      ),
    );
  }
}
