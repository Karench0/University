package main

import "testing"

func TestShift(t *testing.T) {
	cases := []struct {
		text string
		key  int
		want string
	}{
		{"я", 1, "а"}, {"а", -1, "я"},
		{"Абв, 123! ё", 1, "Бвг, 123! ё"},
		{"", 12, ""}, {"абв", 32, "абв"},
		{"я", 65, "а"},
		{"зпзейхечкмескьктуйзеезчужшце", -5, "вквадратезамеченодваавтобуса"},
	}
	for _, c := range cases {
		if got := shift(c.text, c.key); got != c.want {
			t.Errorf("shift(%q, %d) = %q; want %q", c.text, c.key, got, c.want)
		}
	}
}

func TestRoundTrip(t *testing.T) {
	for key := -65; key <= 65; key++ {
		text := alphabet + " АБВ, ё! 123"
		if shift(shift(text, key), -key) != text {
			t.Fatalf("round trip failed: key=%d", key)
		}
	}
}
