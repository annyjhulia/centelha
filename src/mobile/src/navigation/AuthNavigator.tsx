import React, { useEffect, useState } from 'react';
import { ActivityIndicator, View } from 'react-native';
import { NavigationContainer } from '@react-navigation/native';
import { createNativeStackNavigator } from '@react-navigation/native-stack';
import { LoginScreen } from '../views/screens/LoginScreen';
import { RegisterScreen } from '../views/screens/RegisterScreen';
import { HomeScreen } from '../views/screens/HomeScreen';
import { SearchScreen } from '../views/screens/SearchScreen';
import { ShowDetailsScreen } from '../views/screens/ShowDetailsScreen';
import ProfileScreen from '../views/screens/ProfileScreen';
import { FavoritesScreen } from '../views/screens/FavoritesScreen';
import { session } from '../services/session';

export type AuthStackParamList = {
  Login: undefined;
  Register: undefined;
  Home: undefined;
  Search: undefined;
  ShowDetails: { showId?: string } | undefined;
  Profile: undefined;
  Favorites: undefined;
};

const Stack = createNativeStackNavigator<AuthStackParamList>();

export function AuthNavigator() {
  const [isReady, setIsReady] = useState(false);
  const [initialRoute, setInitialRoute] =
    useState<keyof AuthStackParamList>('Login');

  useEffect(() => {
    session.init().then(() => {
      setInitialRoute(session.isAuthenticated() ? 'Home' : 'Login');
      setIsReady(true);
    });
  }, []);

  if (!isReady) {
    return (
      <View style={{ flex: 1, backgroundColor: '#000000', justifyContent: 'center', alignItems: 'center' }}>
        <ActivityIndicator color="#FFFFFF" size="large" />
      </View>
    );
  }

  return (
    <NavigationContainer>
      <Stack.Navigator
        initialRouteName={initialRoute}
        screenOptions={{
          headerShown: false,
          contentStyle: {
            flex: 1,
            backgroundColor: '#000000',
          },
        }}
      >
        <Stack.Screen name="Login" component={LoginScreen} />
        <Stack.Screen name="Register" component={RegisterScreen} />
        <Stack.Screen name="Home" component={HomeScreen} />
        <Stack.Screen name="Search" component={SearchScreen} />
        <Stack.Screen name="ShowDetails" component={ShowDetailsScreen} />
        <Stack.Screen name="Profile" component={ProfileScreen} />
        <Stack.Screen name="Favorites" component={FavoritesScreen} />
      </Stack.Navigator>
    </NavigationContainer>
  );
}
