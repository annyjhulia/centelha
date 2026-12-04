import React, { useMemo } from 'react';
import {
  Image,
  ImageSourcePropType,
  StyleSheet,
  Text,
  TouchableOpacity,
  View,
} from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { useColors } from '../../services/themeStore';

export type TabKey = 'home' | 'search' | 'favorites' | 'profile';

type Tab = {
  key: TabKey;
  label: string;
  icon: ImageSourcePropType;
  activeIcon?: ImageSourcePropType;
  /** Icon color when active — default: colors.text */
  activeTintColor?: string;
};

const TABS: Tab[] = [
  {
    key: 'home',
    label: 'Início',
    icon: require('../../../assets/icons/ic-home.png'),
  },
  {
    key: 'search',
    label: 'Buscar',
    icon: require('../../../assets/icons/ic-search.png'),
  },
  {
    key: 'favorites',
    label: 'Favoritos',
    icon: require('../../../assets/icons/ic-heart.png'),
    activeIcon: require('../../../assets/icons/ic-heart-filled.png'),
    activeTintColor: '#E53935',   // coração vermelho quando ativo
  },
  {
    key: 'profile',
    label: 'Perfil',
    icon: require('../../../assets/icons/ic-profile.png'),
  },
];

type Props = {
  active?: TabKey;
  onPressTab?: (key: TabKey) => void;
};

const BOTTOM_PADDING_MINIMUM = 18;
const BOTTOM_SAFE_AREA_EXTRA = 12;

export function BottomTabBar({ active = 'home', onPressTab }: Props) {
  const colors = useColors();
  const insets = useSafeAreaInsets();

  const paddingBottom = Math.max(
    insets.bottom + BOTTOM_SAFE_AREA_EXTRA,
    BOTTOM_PADDING_MINIMUM,
  );

  const styles = useMemo(
    () =>
      StyleSheet.create({
        wrapper: {
          flexDirection: 'row',
          paddingTop: 12,
          paddingHorizontal: 18,
          backgroundColor: colors.background,
          borderTopWidth: 1,
          borderTopColor: colors.border,
        },
        tab: {
          flex: 1,
          alignItems: 'center',
          justifyContent: 'center',
          gap: 4,
        },
        icon: {
          width: 24,
          height: 24,
        },
        label: {
          fontSize: 12,
          fontWeight: '700',
        },
      }),
    [colors],
  );

  return (
    <View style={[styles.wrapper, { paddingBottom }]}>
      {TABS.map((tab) => {
        const isActive = tab.key === active;
        const tintColor = isActive
          ? (tab.activeTintColor ?? colors.text)
          : colors.muted;
        const labelColor = isActive ? colors.text : colors.muted;

        return (
          <TouchableOpacity
            key={tab.key}
            style={styles.tab}
            activeOpacity={0.7}
            onPress={() => onPressTab?.(tab.key)}
          >
            <Image
              source={isActive && tab.activeIcon ? tab.activeIcon : tab.icon}
              style={[styles.icon, { tintColor }]}
              resizeMode="contain"
            />
            <Text style={[styles.label, { color: labelColor }]}>
              {tab.label}
            </Text>
          </TouchableOpacity>
        );
      })}
    </View>
  );
}
