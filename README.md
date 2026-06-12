# AES Helper

AES Helper is a lightweight Windows desktop application built with WPF (.NET) that provides AES encryption and decryption functionality through a simple graphical interface.

The tool allows users to securely encrypt plaintext into Base64-encoded ciphertext and decrypt previously encrypted data using a shared secret key.

---

## Features

- AES encryption using a user-provided secret key
- AES decryption of encrypted Base64 strings
- Automatic SHA-256 key derivation
- Random Initialization Vector (IV) generation for each encryption
- Base64 output format for easy storage and transmission
- Logging support via Serilog
- Error handling for invalid keys or encrypted data

---

## How It Works

### Encryption Process

1. User enters plaintext.
2. User enters a secret key.
3. The secret key is converted into a 256-bit AES key using SHA-256 hashing.
4. A random 16-byte IV is generated.
5. Plaintext is encrypted using AES.
6. The IV is prepended to the encrypted bytes.
7. The combined result is encoded as a Base64 string.

Output format:

```text
Base64(
    IV (16 bytes)
    +
    CipherText
)
```

### Decryption Process

1. User enters the Base64 encrypted string.
2. User enters the same secret key used during encryption.
3. The secret key is converted into a 256-bit AES key using SHA-256 hashing.
4. The first 16 bytes are extracted as the IV.
5. The remaining bytes are treated as the ciphertext.
6. AES decrypts the data.
7. The original plaintext is displayed.

---

## Technical Details

| Property | Value |
|-----------|--------|
| Algorithm | AES |
| Key Size | 256-bit |
| Key Derivation | SHA-256(secret key) |
| Cipher Mode | CBC (Default .NET AES Mode) |
| Padding | PKCS7 |
| IV Size | 16 bytes |
| Output Format | Base64(IV + CipherText) |

---

## User Interface

### Inputs

| Field | Description |
|---------|-------------|
| Plaintext | Text to encrypt or encrypted Base64 text to decrypt |
| Secret Key | Shared secret used for AES encryption/decryption |
| Mode | Encrypt or Decrypt |

### Output

Displays:

- Encrypted Base64 string
- Decrypted plaintext
- Error messages when operations fail

---

## Example

### Encrypt

Input:

```text
Plaintext:
Hello World

Secret Key:
MySecret123
```

Output:

```text
Q5wQ6A6j6S7Nf1jv5Z5W...
```

### Decrypt

Input:

```text
Cipher Text:
Q5wQ6A6j6S7Nf1jv5Z5W...

Secret Key:
MySecret123
```

Output:

```text
Hello World
```

---

## Logging

The application uses Serilog for logging.

Log files are stored under:

```text
logs/
```

Example:

```text
logs/app-2026-06-12.log
```

Logged events include:

- Application startup
- Application shutdown
- Successful encryption
- Successful decryption
- Encryption errors
- Decryption errors

Logs are retained for 14 days.

---

## Requirements

- Windows 10 or later
- .NET Desktop Runtime
- WPF Support

---

## Technologies Used

- C#
- WPF
- .NET
- System.Security.Cryptography
- Serilog

---

## Building the Project

Clone the repository:

```bash
git clone <repository-url>
```

Open the solution in Visual Studio and build:

```text
Build → Build Solution
```

Run:

```text
F5
```



## Disclaimer

This application is provided as a utility tool for encryption and decryption operations. Users are responsible for safeguarding secret keys and ensuring encrypted data is handled securely.
