package main

import (
	"fmt"
	"strings"
	"unicode"
)

// Алфавит задания: 32 русские буквы без ё.
const alphabet = "абвгдежзийклмнопрстуфхцчшщъыьэюя"

// shift сдвигает буквы на key позиций по кругу.
// Для расшифрования передаётся отрицательный ключ.
func shift(text string, key int) string {
	// Rune позволяет работать с кириллицей по символам.
	letters := []rune(alphabet)
	n := len(letters)
	// Приводим любой ключ к диапазону от 0 до n-1.
	key = (key%n + n) % n
	var result strings.Builder
	// Обрабатываем каждый символ исходного текста.
	for _, ch := range text {
		// Ищем букву без учёта регистра; -1 означает отсутствие.
		index := -1
		for i, letter := range letters {
			if unicode.ToLower(ch) == letter {
				index = i
				break
			}
		}
		// Пробелы, цифры и символы вне алфавита не изменяем.
		if index < 0 {
			result.WriteRune(ch)
			continue
		}
		// Остаток от деления обеспечивает переход через конец.
		encrypted := letters[(index+key)%n]
		// Восстанавливаем верхний регистр исходной буквы.
		if unicode.IsUpper(ch) {
			encrypted = unicode.ToUpper(encrypted)
		}
		result.WriteRune(encrypted)
	}
	// Возвращаем строку из накопленных символов.
	return result.String()
}

func main() {
	// Данные варианта 2 из слайда 15 лекции.
	plain := "криптографическая защита"
	cipher := "зпзейхечкмескьктуйзеезчужшце"
	fmt.Println("Вариант 2. Шифр сдвига. Алфавит без ё.")
	fmt.Println("\nШифрование, k = 12")
	fmt.Println("Исходный текст:", plain)
	// Шифруем открытый текст с ключом 12.
	encrypted := shift(plain, 12)
	fmt.Println("Шифротекст:", encrypted)
	// Обратный сдвиг должен восстановить исходный текст.
	fmt.Println("Обратная проверка:", shift(encrypted, -12))
	fmt.Println("\nРасшифрование, k = 5")
	fmt.Println("Шифротекст:", cipher)
	// Расшифровываем заданную строку: сдвиг на минус 5.
	decrypted := shift(cipher, -5)
	fmt.Println("Расшифрованный текст:", decrypted)
	// Повторное шифрование должно восстановить шифротекст.
	fmt.Println("Обратная проверка:", shift(decrypted, 5))
}
