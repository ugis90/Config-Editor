#!/bin/bash

OUTPUT_FILE="new_passwords.txt"
> "$OUTPUT_FILE"

CHARS='ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789'

for username in "$@"; do
    password=""
    for i in $(seq 1 12); do
        password="${password}${CHARS:RANDOM%${#CHARS}:1}"
    done
    echo "${username}:${password}" >> "$OUTPUT_FILE"
done
