module.exports = async function (context, req) {
    const apiKey = process.env.AZURE_SEARCH_API_KEY;
    const serviceUrl = process.env.AZURE_SEARCH_SERVICE_URL;
    const supportedIndexes = new Set(['courses', 'papers']);
    const indexName = req.query.index || 'courses';

    if (!apiKey || !serviceUrl) {
        context.log.error(
            'Azure Search environment variables are not configured.'
        );
        context.res = {
            status: 500,
            body: { error: 'Azure Search is not configured.' }
        };
        return;
    }

    if (!supportedIndexes.has(indexName)) {
        context.res = {
            status: 400,
            body: { error: 'Unsupported Azure Search index.' }
        };
        return;
    }

    const parameters = new URLSearchParams({
        'api-version': '2020-06-30'
    });

    const search = req.query.search;
    const filter = req.query.filter;
    const facet = req.query.facet;

    if (search) {
        parameters.set('search', search);
    }
    if (filter) {
        parameters.set(
            '$filter',
            filter.replace(/^\$filter=/i, '')
        );
    }
    if (facet) {
        parameters.set('facet', facet);
    }

    const endpoint =
        `${serviceUrl.replace(/\/+$/, '')}/indexes/` +
        `${encodeURIComponent(indexName)}/docs?${parameters.toString()}`;

    try {
        const response = await fetch(endpoint, {
            headers: {
                'Content-Type': 'application/json',
                'api-key': apiKey
            }
        });

        const body = await response.text();

        if (!response.ok) {
            context.log.warn(
                `Azure Search returned status ${response.status}.`
            );
            context.res = {
                status: response.status,
                body: { error: 'Azure Search request failed.' }
            };
            return;
        }

        context.res = {
            status: 200,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.parse(body)
        };
    } catch (error) {
        context.log.error('Could not reach Azure Search.', error);
        context.res = {
            status: 502,
            body: { error: 'Could not reach Azure Search.' }
        };
    }
};
