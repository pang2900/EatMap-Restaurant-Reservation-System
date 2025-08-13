import fs from 'fs';
import path from 'path';

const apiDir = path.join(process.cwd(), 'src', 'api');

function checkApiPaths() {
    console.log('Starting API path check...');
    let hasErrors = false;

    fs.readdirSync(apiDir).forEach(file => {
        if (file.endsWith('.js')) {
            const filePath = path.join(apiDir, file);
            const content = fs.readFileSync(filePath, 'utf8');
            const lines = content.split('\n');

            lines.forEach((line, index) => {
                // Look for patterns like api.get('/api/...') or api.post('/api/...')
                // This regex specifically targets '/api/' appearing after api.get/post/put/delete
                const regex = /api\.(get|post|put|delete|patch)\(['"`']\/api\//;
                if (regex.test(line)) {
                    console.error(`Error: Hardcoded '/api/' found in ${file} at line ${index + 1}:`);
                    console.error(`  ${line.trim()}`);
                    hasErrors = true;
                }
            });
        }
    });

    if (!hasErrors) {
        console.log('API path check completed: No hardcoded "/api/" found in service modules.');
    } else {
        console.error('API path check completed: Found hardcoded "/api/" in some service modules. Please review.');
        process.exit(1); // Exit with an error code
    }
}

checkApiPaths();