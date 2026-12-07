import 'package:material_ui/material_ui.dart';
import 'package:flutter_svg/flutter_svg.dart';
import '../core/auth/auth_state.dart';
import '../widgets/footer.dart';
import 'dashboard_page.dart';
import 'profile_page.dart';
import 'tokens_page.dart';
import 'users_page.dart';

// HomePage ialah shell utama selepas login.
// NavigationBar dan Footer kekal sama ketika page bertukar.
class HomePage extends StatefulWidget {
  const HomePage({super.key, required this.auth});

  final AuthState auth;

  @override
  State<HomePage> createState() => _HomePageState();
}

class _HomePageState extends State<HomePage> {
  int _selectedIndex = 0;
  late final List<Widget> _pages;

  @override
  void initState() {
    super.initState();

    // Setiap page menerima API service yang sama.
    _pages = [
      DashboardPage(auth: widget.auth),
      UsersPage(api: widget.auth.api),
      TokensPage(api: widget.auth.api),
      ProfilePage(auth: widget.auth)
    ];
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      // Header ini kekal sama. Hanya content dalam IndexedStack berubah.
      appBar: AppBar(
        title: Row(
          mainAxisSize: MainAxisSize.min,
          children:[
            SvgPicture.asset(
              'assets/images/travelbuddylogo.svg',
              height: 55,
              width: 55,
            ),
          ],
        ),
        centerTitle: true,
        actions: [
          IconButton(
            tooltip: 'Logout',
            onPressed: () {
              widget.auth.logout();
            },
            icon: const Icon(Icons.logout),
          ),
        ],
      ),
      
      body: Column(
        children: [
          // IndexedStack mengekalkan state setiap page ketika tab bertukar.
          Expanded(
            child: IndexedStack(
              index: _selectedIndex,
              children: _pages,
            ),
          ),

          // Footer berada dalam shell supaya sentiasa muncul pada setiap tab.
          const Padding(
            padding: EdgeInsets.all(12),
            child: Footer(),
          ),
        ],
      ),
      bottomNavigationBar: NavigationBar(
        selectedIndex: _selectedIndex,
        onDestinationSelected: (index) {
          setState(() => _selectedIndex = index);
        },
        destinations: const [
          NavigationDestination(
            icon: Icon(Icons.dashboard_outlined),
            selectedIcon: Icon(Icons.dashboard),
            label: 'Home',
          ),
          NavigationDestination(
            icon: Icon(Icons.people_outline),
            selectedIcon: Icon(Icons.people),
            label: 'Users',
          ),
          NavigationDestination(
            icon: Icon(Icons.key_outlined),
            selectedIcon: Icon(Icons.key),
            label: 'Tokens',
          ),
          NavigationDestination(
            icon: Icon(Icons.person_outline),
            selectedIcon: Icon(Icons.person),
            label: 'Profile',
          ),
        ],
      ),
    );
  }
}
