import 'package:material_ui/material_ui.dart';

import '../core/auth/auth_state.dart';
import '../core/services/api_service.dart';
import '../models/profile_model.dart';

// ProfilePage mempunyai dua mode:
// 1. View mode untuk membaca data.
// 2. Edit mode untuk mengubah data.
class ProfilePage extends StatefulWidget {
  const ProfilePage({super.key, required this.auth});

  final AuthState auth;

  @override
  State<ProfilePage> createState() => _ProfilePageState();
}

class _ProfilePageState extends State<ProfilePage> {
  final _formKey = GlobalKey<FormState>();
  final _nameController = TextEditingController();
  final _emailController = TextEditingController();
  final _dateOfBirthController = TextEditingController();
  final _address1Controller = TextEditingController();
  final _address2Controller = TextEditingController();
  final _address3Controller = TextEditingController();
  final _postcodeController = TextEditingController();
  final _cityController = TextEditingController();
  final _stateController = TextEditingController();
  final _countryController = TextEditingController();

  ProfileModel? _profile;
  DateTime? _dateOfBirth;
  bool _isLoading = true;
  bool _isEditing = false;
  bool _isSaving = false;
  String? _errorMessage;

  @override
  void initState() {
    super.initState();
    _loadProfile();
  }

  @override
  void dispose() {
    _nameController.dispose();
    _emailController.dispose();
    _dateOfBirthController.dispose();
    _address1Controller.dispose();
    _address2Controller.dispose();
    _address3Controller.dispose();
    _postcodeController.dispose();
    _cityController.dispose();
    _stateController.dispose();
    _countryController.dispose();
    super.dispose();
  }

  Future<void> _loadProfile() async {
    setState(() {
      _isLoading = true;
      _errorMessage = null;
    });

    try {
      final profile = await widget.auth.api.getProfile();
      if (!mounted) return;
      setState(() {
        _profile = profile;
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

  void _startEdit() {
    final profile = _profile;
    if (profile == null) return;

    _nameController.text = profile.name;
    _emailController.text = profile.email;
    _address1Controller.text = profile.address1 ?? '';
    _address2Controller.text = profile.address2 ?? '';
    _address3Controller.text = profile.address3 ?? '';
    _postcodeController.text = profile.postcode ?? '';
    _cityController.text = profile.city ?? '';
    _stateController.text = profile.state ?? '';
    _countryController.text = profile.country ?? '';
    _dateOfBirth = profile.dateOfBirth;
    _dateOfBirthController.text = _formatDate(_dateOfBirth);

    setState(() => _isEditing = true);
  }

  void _cancelEdit() {
    setState(() => _isEditing = false);
  }

  Future<void> _pickDateOfBirth() async {
    final picked = await showDatePicker(
      context: context,
      initialDate: _dateOfBirth ?? DateTime(2000, 1, 1),
      firstDate: DateTime(1900),
      lastDate: DateTime.now(),
    );

    if (picked != null && mounted) {
      setState(() {
        _dateOfBirth = picked;
        _dateOfBirthController.text = _formatDate(picked);
      });
    }
  }

  Future<void> _saveProfile() async {
    if (!_formKey.currentState!.validate()) return;

    setState(() {
      _isSaving = true;
      _errorMessage = null;
    });

    try {
      final profile = await widget.auth.api.updateProfile(
        name: _nameController.text.trim(),
        dateOfBirth: _dateOfBirth,
        address1: _address1Controller.text,
        address2: _address2Controller.text,
        address3: _address3Controller.text,
        postcode: _postcodeController.text,
        city: _cityController.text,
        state: _stateController.text,
        country: _countryController.text,
      );

      if (!mounted) return;
      setState(() {
        _profile = profile;
        _isEditing = false;
        _isSaving = false;
      });

      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Profile berjaya dikemaskini.')),
      );
    } on ApiException catch (error) {
      if (!mounted) return;
      setState(() {
        _errorMessage = error.message;
        _isSaving = false;
      });
    }
  }

  String _formatDate(DateTime? value) {
    if (value == null) return '-';
    return '${value.day}/${value.month}/${value.year}';
  }

  String _value(String? value) =>
      value == null || value.trim().isEmpty ? '-' : value;

  @override
  Widget build(BuildContext context) {
    if (_isLoading) {
      return const Center(child: CircularProgressIndicator());
    }

    if (_errorMessage != null && _profile == null) {
      return Center(child: Text(_errorMessage!));
    }

    return ListView(
      padding: const EdgeInsets.all(24),
      children: [
        Row(
          children: [
            Expanded(
              child: Text(
                'Profile',
                style: Theme.of(context).textTheme.headlineSmall,
              ),
            ),
            if (!_isEditing)
              FilledButton.icon(
                onPressed: _startEdit,
                icon: const Icon(Icons.edit),
                label: const Text('Edit'),
              ),
          ],
        ),
        const SizedBox(height: 16),
        if (_isEditing) _buildEditForm() else _buildViewMode(),
      ],
    );
  }

  Widget _buildViewMode() {
    final profile = _profile!;

    return Card(
      child: Padding(
        padding: const EdgeInsets.all(20),
        child: Column(
          children: [
            _InfoRow(label: 'User ID', value: profile.id.toString()),
            _InfoRow(label: 'Nama', value: profile.name),
            _InfoRow(label: 'Email', value: profile.email),
            _InfoRow(
              label: 'Tarikh lahir',
              value: _formatDate(profile.dateOfBirth),
            ),
            _InfoRow(label: 'Address 1', value: _value(profile.address1)),
            _InfoRow(label: 'Address 2', value: _value(profile.address2)),
            _InfoRow(label: 'Address 3', value: _value(profile.address3)),
            _InfoRow(label: 'Postcode', value: _value(profile.postcode)),
            _InfoRow(label: 'City', value: _value(profile.city)),
            _InfoRow(label: 'State', value: _value(profile.state)),
            _InfoRow(label: 'Country', value: _value(profile.country)),
          ],
        ),
      ),
    );
  }

  Widget _buildEditForm() {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(20),
        child: Form(
          key: _formKey,
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              TextFormField(
                initialValue: _profile?.id.toString(),
                readOnly: true,
                decoration: const InputDecoration(
                  labelText: 'User ID',
                  border: OutlineInputBorder(),
                ),
              ),
              const SizedBox(height: 16),
              TextFormField(
                controller: _nameController,
                decoration: const InputDecoration(
                  labelText: 'Nama',
                  border: OutlineInputBorder(),
                ),
                validator: (value) => value == null || value.trim().isEmpty
                    ? 'Nama wajib diisi'
                    : null,
              ),
              const SizedBox(height: 16),
              TextFormField(
                controller: _emailController,
                readOnly: true,
                decoration: const InputDecoration(
                  labelText: 'Email',
                  filled: true,
                  fillColor: Colors.grey,
                  suffixIcon: Icon(Icons.lock_outline),
                  border: OutlineInputBorder(),
                ),
              ),
              const SizedBox(height: 16),
              TextFormField(
                readOnly: true,
                controller: _dateOfBirthController,
                onTap: _pickDateOfBirth,
                decoration: const InputDecoration(
                  labelText: 'Tarikh lahir',
                  suffixIcon: Icon(Icons.calendar_today),
                  border: OutlineInputBorder(),
                ),
              ),
              const SizedBox(height: 16),
              _textField(_address1Controller, 'Address 1'),
              const SizedBox(height: 16),
              _textField(_address2Controller, 'Address 2'),
              const SizedBox(height: 16),
              _textField(_address3Controller, 'Address 3'),
              const SizedBox(height: 16),
              _textField(_postcodeController, 'Postcode'),
              const SizedBox(height: 16),
              _textField(_cityController, 'City'),
              const SizedBox(height: 16),
              _textField(_stateController, 'State'),
              const SizedBox(height: 16),
              _textField(_countryController, 'Country'),
              if (_errorMessage != null) ...[
                const SizedBox(height: 16),
                Text(
                  _errorMessage!,
                  style: TextStyle(
                    color: Theme.of(context).colorScheme.error,
                  ),
                ),
              ],
              const SizedBox(height: 24),
              Row(
                mainAxisAlignment: MainAxisAlignment.end,
                children: [
                  TextButton(
                    onPressed: _isSaving ? null : _cancelEdit,
                    child: const Text('Cancel'),
                  ),
                  const SizedBox(width: 12),
                  FilledButton.icon(
                    onPressed: _isSaving ? null : _saveProfile,
                    icon: const Icon(Icons.save),
                    label: _isSaving
                        ? const Text('Saving...')
                        : const Text('Save'),
                  ),
                ],
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _textField(TextEditingController controller, String label) {
    return TextFormField(
      controller: controller,
      decoration: InputDecoration(
        labelText: label,
        border: const OutlineInputBorder(),
      ),
    );
  }
}

class _InfoRow extends StatelessWidget {
  const _InfoRow({required this.label, required this.value});

  final String label;
  final String value;

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 10),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          SizedBox(
            width: 140,
            child: Text(
              label,
              style: const TextStyle(fontWeight: FontWeight.bold),
            ),
          ),
          Expanded(child: Text(value)),
        ],
      ),
    );
  }
}
