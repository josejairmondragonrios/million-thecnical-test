import os
import requests
import subprocess
import json

def get_modified_cs_files():
    result = subprocess.run(
        ["git", "diff", "--name-only", "origin/main...HEAD"],
        stdout=subprocess.PIPE,
        text=True
    )
    files = result.stdout.strip().split("\n")
    return [f for f in files if f.endswith(".cs")]

def get_diff_for_file(file_path):
    result = subprocess.run(
        ["git", "diff", "origin/main...HEAD", file_path],
        stdout=subprocess.PIPE,
        text=True
    )
    return result.stdout

def extract_modified_lines(diff_text):
    lines = []
    for line in diff_text.split("\n"):
        if line.startswith("+") and not line.startswith("+++"):
            lines.append(line[1:])
    return lines

def generate_suggestion(code_line):
    # Simulated AI suggestion (replace with real Copilot call if available)
    return f"Sugerencia: considera mejorar esta línea -> '{code_line.strip()}'"

def post_comment_to_pr(repo, pr_number, body, path, position, token):
    url = f"https://api.github.com/repos/{repo}/pulls/{pr_number}/comments"
    headers = {
        "Authorization": f"Bearer {token}",
        "Accept": "application/vnd.github+json"
    }
    payload = {
        "body": body,
        "path": path,
        "position": position,
        "commit_id": get_latest_commit_sha(),
    }
    response = requests.post(url, headers=headers, json=payload)
    if response.status_code == 201:
        print(f"Comentario publicado en {path}")
    else:
        print(f"Error al comentar: {response.status_code} - {response.text}")

def get_latest_commit_sha():
    result = subprocess.run(["git", "rev-parse", "HEAD"], stdout=subprocess.PIPE, text=True)
    return result.stdout.strip()

def get_pr_number():
    event_path = os.environ.get("GITHUB_EVENT_PATH")
    if event_path and os.path.exists(event_path):
        with open(event_path, "r") as f:
            event_data = json.load(f)
            return event_data["number"]
    return None

def main():
    repo = os.environ.get("GITHUB_REPOSITORY")
    token = os.environ.get("GITHUB_TOKEN")
    pr_number = get_pr_number()

    if not all([repo, token, pr_number]):
        print("Faltan variables de entorno necesarias.")
        return

    modified_files = get_modified_cs_files()
    for file_path in modified_files:
        diff = get_diff_for_file(file_path)
        lines = extract_modified_lines(diff)
        for i, line in enumerate(lines):
            suggestion = generate_suggestion(line)
            post_comment_to_pr(repo, pr_number, suggestion, file_path, i + 1, token)

if __name__ == "__main__":
    main()
