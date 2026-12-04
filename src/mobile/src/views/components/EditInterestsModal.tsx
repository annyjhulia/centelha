import React, { useState, useMemo } from 'react';
import {
  Modal,
  SafeAreaView,
  StyleSheet,
  Text,
  TouchableOpacity,
  View,
} from 'react-native';
import { PrimaryButton } from './PrimaryButton';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

const ALL_GENRES = [
  'Musical', 'Dança', 'Drama', 'Infantil',
  'Ópera', 'Comédia', 'Circo', 'Clássico',
];

type Props = {
  visible: boolean;
  onClose: () => void;
  initialInterests: string[];
};

export function EditInterestsModal({ visible, onClose, initialInterests }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  const [selected, setSelected] = useState<string[]>(initialInterests);
  const [saved, setSaved] = useState(false);

  function toggle(genre: string) {
    setSelected((prev) =>
      prev.includes(genre) ? prev.filter((g) => g !== genre) : [...prev, genre],
    );
  }

  function handleSave() {
    setSaved(true);
    setTimeout(() => {
      setSaved(false);
      onClose();
    }, 900);
  }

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
          <TouchableOpacity onPress={onClose} activeOpacity={0.7}>
            <Text style={styles.cancel}>Cancelar</Text>
          </TouchableOpacity>
          <Text style={styles.title}>Meus Interesses</Text>
          <View style={{ width: 64 }} />
        </View>

        <Text style={styles.subtitle}>
          Selecione os estilos que você curte para personalizar suas recomendações.
        </Text>

        <View style={styles.chips}>
          {ALL_GENRES.map((genre) => {
            const isSelected = selected.includes(genre);
            return (
              <TouchableOpacity
                key={genre}
                style={[styles.chip, isSelected && styles.chipSelected]}
                activeOpacity={0.75}
                onPress={() => toggle(genre)}
              >
                <Text style={[styles.chipText, isSelected && styles.chipTextSelected]}>
                  {genre}
                </Text>
              </TouchableOpacity>
            );
          })}
        </View>

        <Text style={styles.count}>
          {selected.length} interesse{selected.length !== 1 ? 's' : ''} selecionado{selected.length !== 1 ? 's' : ''}
        </Text>

        {saved && <Text style={styles.savedMsg}>✓ Interesses atualizados!</Text>}

        <View style={styles.footer}>
          <PrimaryButton
            title="Salvar interesses"
            onPress={handleSave}
          />
        </View>
      </SafeAreaView>
    </Modal>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    container: { flex: 1, backgroundColor: c.background },
    header: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', paddingHorizontal: 22, paddingTop: 20, paddingBottom: 16, borderBottomWidth: 1, borderBottomColor: c.border },
    cancel: { color: c.primary, fontSize: 16, fontWeight: '600', width: 64 },
    title: { color: c.text, fontSize: 18, fontWeight: '800' },
    subtitle: { color: c.muted, fontSize: 14, lineHeight: 20, paddingHorizontal: 22, paddingTop: 20, paddingBottom: 8 },
    chips: { flexDirection: 'row', flexWrap: 'wrap', paddingHorizontal: 22, paddingTop: 16, gap: 12 },
    chip: { borderWidth: 1.5, borderColor: c.border, borderRadius: 50, paddingHorizontal: 20, paddingVertical: 10, backgroundColor: c.surface },
    chipSelected: { backgroundColor: c.text, borderColor: c.text },
    chipText: { color: c.muted, fontSize: 15, fontWeight: '600' },
    chipTextSelected: { color: c.background },
    count: { color: c.muted, fontSize: 13, fontWeight: '500', paddingHorizontal: 22, marginTop: 20 },
    savedMsg: { color: '#4CAF50', fontSize: 15, fontWeight: '700', textAlign: 'center', marginTop: 12 },
    footer: { paddingHorizontal: 22, marginTop: 'auto', paddingBottom: 8 },
  });
}
