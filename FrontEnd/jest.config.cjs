module.exports = { testEnvironment: 'jsdom', setupFilesAfterEnv: ['<rootDir>/src/tests/setup.js'], testMatch: ['**/*.test.jsx'], transform: { '^.+\\.[jt]sx?$': 'babel-jest' } };
