# CloudScale — Automated CI/CD Secret Leak Prevention & PR Gatekeeper

**Automating secret detection and preventing exposed credentials from entering protected branches.**

## Overview

CloudScale is a CI/CD security automation project designed to detect exposed secrets in source code and prevent insecure code changes from being merged into protected branches.

The solution integrates **Gitleaks** with **GitHub Actions** to automatically scan pull requests for sensitive information such as API keys, access tokens, passwords, and other credentials.

When a potential secret is detected, the security workflow fails, providing an automated security gate before code can be merged.

The project demonstrates how security can be integrated into the software development lifecycle through a DevSecOps approach.

## Problem Statement

Hardcoded credentials are a common source of security vulnerabilities in software repositories.

Developers may accidentally commit:
- Cloud provider credentials.
- API keys and access tokens.
- Database connection strings.
- Application passwords.
- Private keys and other sensitive configuration values.

Without automated security checks, these credentials may enter the main codebase, exposing applications and infrastructure to unauthorised access.

CloudScale addresses this problem by introducing automated secret scanning into the pull request workflow.

## Objectives

- Automate secret detection during pull requests.
- Prevent pull requests containing exposed credentials from passing security checks.
- Enforce security checks before code merges.
- Generate security incident notifications.
- Establish an auditable security monitoring process.

## Architecture

### Current implementation

```text
Developer
    |
    v
GitHub Pull Request
    |
    v
GitHub Actions
    |
    v
Gitleaks Secret Scanner
    |
    +----------------------+
    |                      |
    v                      v
  PASS                   FAILURE
    |                      |
    v                      v
Security check          Workflow fails
succeeds                    |
                            v
                     PR merge blocked
                     when branch rules
                     are enforced
```

### Planned AWS integration

```text
GitHub Actions
      |
      v
  API Gateway
      |
      v
    Lambda
      |
      +----------+
      |          |
      v          v
 CloudWatch     SNS
                  |
                  v
           Security Team
```

The AWS notification architecture is planned for a subsequent implementation phase.

## Technology Stack

| Technology | Purpose |
|---|---|
| GitHub | Source code management |
| GitHub Actions | CI/CD automation |
| Gitleaks | Secret detection |
| YAML | Workflow configuration |
| AWS Lambda | Planned incident processing |
| Amazon API Gateway | Planned webhook endpoint |
| Amazon SNS | Planned security notifications |
| AWS Secrets Manager | Planned secure secret storage |

## Implementation

### 1. Automated pull request scanning

The GitHub Actions workflow is triggered when a pull request targets the `main` or `develop` branches.

### 2. Gitleaks integration

Gitleaks scans the repository for patterns matching exposed credentials.

The workflow uses the Gitleaks GitHub Action and checks out the repository's full Git history.

### 3. Security gate enforcement

When Gitleaks detects a potential secret, the workflow returns a failure.

The failed check can be configured as a required status check in GitHub branch protection rules, preventing the pull request from being merged.

### 4. Security incident notification

A notification step is included in the workflow for reporting failed secret scans.

The AWS-based notification processing component is planned for a subsequent phase.

## Testing and Validation

The secret detection workflow was tested by deliberately introducing a fabricated AWS-style access key into a test pull request.

**Test scenario:**

1. Created a separate test branch.
2. Added a deliberately fabricated credential to a source file.
3. Committed and pushed the change.
4. Opened a pull request against the target branch.
5. GitHub Actions triggered the security workflow.
6. Gitleaks identified the exposed credential.
7. The security scanning job failed as expected.

**Result:** Successful detection of the test credential.

No real credentials were used during testing.


## Project Status

| Component | Status |
|---|---|
| GitHub repository | Implemented |
| GitHub Actions workflow | Implemented |
| Gitleaks integration | Implemented |
| Secret detection validation | Tested successfully |
| Branch protection enforcement | Pending verification |
| AWS API Gateway integration | Planned |
| AWS Lambda processing | Planned |
| Amazon SNS notifications | Planned |
| AWS Secrets Manager integration | Planned |
| CloudWatch audit logging | Planned |


## Key Learning Outcomes

This project explores practical implementation of:

- DevSecOps and shift-left security.
- CI/CD pipeline security.
- Automated secret detection.
- GitHub Actions workflow design.
- Pull request security controls.
- Cloud-native event-driven architecture.
- AWS IAM and least-privilege access.
- Security incident handling and monitoring.

---

**Project:** CloudScale — Automated CI/CD Secret Leak Prevention & PR Gatekeeper

**Focus:** DevSecOps | CI/CD Security | Cloud Engineering | Secret Management