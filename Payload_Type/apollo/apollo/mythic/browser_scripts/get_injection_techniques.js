function(task, responses) {
    if (task.status.includes("error")) {
        const combined = responses.reduce((prev, cur) => prev + cur, "");
        return { "plaintext": combined };
    } else if (responses.length > 0) {
        let techniques = [];
        for (let i = 0; i < responses.length; i++) {
            try {
                techniques = techniques.concat(JSON.parse(responses[i]));
            } catch (error) {
                console.log(error);
                const combined = responses.reduce((prev, cur) => prev + cur, "");
                return { "plaintext": combined };
            }
        }

        let domains = {};
        let domainOrder = [];
        for (let i = 0; i < techniques.length; i++) {
            let info = techniques[i];
            let domainId = info["domain_id"] || info["domain_name"] || "unknown";
            if (domains[domainId] === undefined) {
                domains[domainId] = {
                    "id": domainId,
                    "name": info["domain_name"] || domainId,
                    "canUnload": info["can_unload"] === true,
                    "source": info["source"] || "",
                    "techniques": []
                };
                domainOrder.push(domainId);
            }

            domains[domainId]["canUnload"] = domains[domainId]["canUnload"] || info["can_unload"] === true;
            domains[domainId]["techniques"].push(info);
        }

        domainOrder.sort((left, right) => {
            if (left === "builtin") {
                return -1;
            }
            if (right === "builtin") {
                return 1;
            }
            return domains[left]["name"].localeCompare(domains[right]["name"]);
        });

        let headers = [
            { "plaintext": "domain", "type": "button", "cellStyle": {}, "width": 130, "disableSort": true },
            { "plaintext": "set", "type": "button", "cellStyle": {}, "width": 90, "disableSort": true },
            { "plaintext": "name", "type": "string", "cellStyle": {}, "fillWidth": true },
            { "plaintext": "source", "type": "string", "cellStyle": {}, "width": 120 },
            { "plaintext": "id", "type": "string", "cellStyle": {}, "fillWidth": true },
        ];

        let tables = [];
        for (let i = 0; i < domainOrder.length; i++) {
            let domain = domains[domainOrder[i]];
            let rows = [{
                "rowStyle": { "fontWeight": "bold" },
                "domain": {
                    "button": {
                        "name": "unload domain",
                        "type": "task",
                        "disabled": !domain["canUnload"],
                        "ui_feature": "unload_injection_technique_domain",
                        "parameters": {
                            "domain_id": domain["id"],
                            "domain_name": domain["name"]
                        },
                        "cellStyle": {},
                        "getConfirmation": true,
                        "hoverText": "Unload isolated AppDomain"
                    }
                },
                "set": { "plaintext": "" },
                "name": { "plaintext": domain["name"] + " (" + domain["techniques"].length + ")", "cellStyle": {} },
                "source": { "plaintext": domain["source"], "cellStyle": {} },
                "id": { "plaintext": domain["id"], "cellStyle": {}, "copyIcon": true },
            }];

            for (let j = 0; j < domain["techniques"].length; j++) {
                let info = domain["techniques"][j];
                rows.push({
                    "rowStyle": info["is_current"] ? { "backgroundColor": "#163216" } : {},
                    "domain": { "plaintext": "" },
                    "set": {
                        "button": {
                            "name": "set",
                            "type": "task",
                            "disabled": info["is_current"],
                            "ui_feature": "set_injection_technique",
                            "parameters": {
                                "id": info["id"],
                                "name": info["name"]
                            },
                            "cellStyle": {}
                        }
                    },
                    "name": { "plaintext": info["name"], "cellStyle": {} },
                    "source": { "plaintext": info["source"], "cellStyle": {} },
                    "id": { "plaintext": info["id"], "cellStyle": {}, "copyIcon": true },
                });
            }

            tables.push({
                "headers": headers,
                "rows": rows,
                "title": "Injection Techniques - " + domain["name"],
            });
        }

        return { "table": tables };
    } else {
        return { "plaintext": "No response yet from agent..." };
    }
}
