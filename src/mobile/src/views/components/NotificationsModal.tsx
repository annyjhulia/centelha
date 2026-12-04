import React, { useMemo } from 'react';
import {
  Modal,
  SafeAreaView,
  ScrollView,
  StyleSheet,
  Text,
  TouchableOpacity,
  View,
} from 'react-native';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

type Notification = {
  id: string;
  title: string;
  body: string;
  time: string;
  unread: boolean;
};

const MOCK_NOTIFICATIONS: Notification[] = [
  {
    id: '1',
    title: 'Estreia hoje! 🎭',
    body: 'Les Misérables começa sua temporada esta noite. Garanta seu ingresso.',
    time: 'Agora',
    unread: true,
  },
  {
    id: '2',
    title: 'Últimos ingressos',
    body: 'A Noviça Rebelde tem apenas 12 ingressos restantes para este fim de semana.',
    time: '2h atrás',
    unread: true,
  },
  {
    id: '3',
    title: 'Recomendação para você',
    body: 'Com base no seu histórico, você pode gostar de Romeu e Julieta.',
    time: 'Ontem',
    unread: false,
  },
  {
    id: '4',
    title: 'Temporada estendida',
    body: 'Musical Hairspray prorrogou a temporada até março. Novas datas disponíveis.',
    time: '3 dias atrás',
    unread: false,
  },
];

type Props = {
  visible: boolean;
  onClose: () => void;
};

export function NotificationsModal({ visible, onClose }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  return (
    <Modal
      visible={visible}
      animationType="slide"
      presentationStyle="pageSheet"
      onRequestClose={onClose}
    >
      <SafeAreaView style={styles.container}>
        {/* Header */}
        <View style={styles.header}>
          <Text style={styles.title}>Notificações</Text>
          <TouchableOpacity style={styles.closeBtn} onPress={onClose} activeOpacity={0.7}>
            <Text style={styles.closeBtnText}>✕</Text>
          </TouchableOpacity>
        </View>

        <ScrollView showsVerticalScrollIndicator={false}>
          {MOCK_NOTIFICATIONS.map((notif) => (
            <TouchableOpacity
              key={notif.id}
              style={[styles.item, notif.unread && styles.itemUnread]}
              activeOpacity={0.75}
            >
              <View style={styles.itemLeft}>
                <Text style={styles.itemIcon}>🔔</Text>
                {notif.unread && <View style={styles.dot} />}
              </View>

              <View style={styles.itemContent}>
                <View style={styles.itemTop}>
                  <Text style={styles.itemTitle}>{notif.title}</Text>
                  <Text style={styles.itemTime}>{notif.time}</Text>
                </View>
                <Text style={styles.itemBody} numberOfLines={2}>
                  {notif.body}
                </Text>
              </View>
            </TouchableOpacity>
          ))}
        </ScrollView>
      </SafeAreaView>
    </Modal>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    container: { flex: 1, backgroundColor: c.background },
    header: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', paddingHorizontal: 22, paddingTop: 20, paddingBottom: 16, borderBottomWidth: 1, borderBottomColor: c.border },
    title: { color: c.text, fontSize: 22, fontWeight: '800' },
    closeBtn: { width: 36, height: 36, borderRadius: 18, backgroundColor: c.surface, alignItems: 'center', justifyContent: 'center' },
    closeBtnText: { color: c.muted, fontSize: 14, fontWeight: '700' },
    item: { flexDirection: 'row', paddingHorizontal: 22, paddingVertical: 16, borderBottomWidth: 1, borderBottomColor: c.border, gap: 14 },
    itemUnread: { backgroundColor: 'rgba(47, 128, 237, 0.06)' },
    itemLeft: { alignItems: 'center', gap: 6, paddingTop: 2 },
    itemIcon: { fontSize: 22 },
    dot: { width: 8, height: 8, borderRadius: 4, backgroundColor: c.primary },
    itemContent: { flex: 1, gap: 4 },
    itemTop: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'flex-start', gap: 8 },
    itemTitle: { color: c.text, fontSize: 15, fontWeight: '700', flex: 1 },
    itemTime: { color: c.muted, fontSize: 12, fontWeight: '500', flexShrink: 0 },
    itemBody: { color: c.muted, fontSize: 14, lineHeight: 20 },
  });
}
