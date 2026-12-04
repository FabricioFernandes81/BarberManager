export async function handlerResponse(response) {
    if(!response.ok){
        const errorData = await response.text();
        let errorMessage = response.statusText;
        
        try {
            if (errorData) {
                const parced = JSON.parse(errorData);
                errorMessage = parced.message || parced.error || errorMessage;
            }
        } catch (e) 
        {
            errorMessage = errorData || errorMessage;

        }
        throw new Error(errorMessage || `Error: ${response.status}`);
    }
    const contentType = response.headers.get('content-type');
    if (response.status === 204 || !contentType || !contentType.includes("application/json")) {
    return null;
  }

  return await response.json();


}